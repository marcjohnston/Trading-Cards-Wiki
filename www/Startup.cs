using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SpaServices.AngularCli;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Reflection;
using System.Text;
using TradingCardsWiki.Providers.Checklists;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Genres;
using TradingCardsWiki.Providers.Images;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Manufacturers;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.Providers.Releases;
using TradingCardsWiki.Providers.Settings;
using TradingCardsWiki.Database.Entities;
using TradingCardsWiki.www.DbContext;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.MailServices;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.Rights;
using TradingCardsWiki.www.Settings;
using TradingCardsWiki.www.SiteStatus;
using Microsoft.Data.Sqlite;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.www
{
  public class Startup
  {
    public Startup(IConfiguration configuration)
    {
      Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    private Type GetServiceProviderTypeByName(string serviceProviderConfigurationName)
    {
      if (String.IsNullOrEmpty(serviceProviderConfigurationName))
        throw new ArgumentNullException("serviceProviderConfigurationName");
      string? serviceProviderName = Configuration[serviceProviderConfigurationName];
      if (serviceProviderName == null)
        throw new Exception($"A required configuration entry is missing or empty for ServiceProviders:{serviceProviderConfigurationName}.");
      Type? serviceProviderType = Type.GetType(serviceProviderName);
      if (serviceProviderType == null)
        throw new Exception($"The ServiceProvider {serviceProviderName} was not found.");
      return serviceProviderType;
    }

    /// <summary>
    /// This method gets called by the runtime. Use this method to add services to the container.
    /// </summary>
    /// <param name="services"></param>
    public void ConfigureServices(IServiceCollection services)
    {
      services.AddScoped(typeof(IReleasesProvider), typeof(ReleasesProvider));
      services.AddScoped(typeof(ICardSetsProvider), typeof(CardSetsProvider)); 
      services.AddScoped(typeof(IManufacturersProvider), typeof(ManufacturersProvider));
      services.AddScoped(typeof(IImagesProvider), typeof(ImagesProvider));
      services.AddScoped(typeof(IChecklistsProvider), typeof(ChecklistsProvider));
      services.AddTransient(typeof(ILoggingProvider), typeof(LoggingProvider)); // Logging needs a new Context each time the logging services are requested so that the Context is clean.
      services.AddScoped(typeof(IProfilingProvider), typeof(ProfilingProvider));
      services.AddScoped(typeof(IGenresProvider), typeof(GenresProvider));
      services.AddScoped(typeof(ICardSizesProvider), typeof(CardSizesProvider));
      services.AddScoped(typeof(ISettingsProvider), typeof(SettingsProvider));
      services.AddScoped(typeof(ISiteStatusSetting), typeof(SiteStatusSetting)); // There is no interface
      services.AddSingleton(typeof(IPushNotificationsService), typeof(PushNotificationsService)); // Maintains state to track connections.
      services.AddSingleton(typeof(ISettingsService), typeof(SettingsService)); // Maintains state by caching settings.
      services.AddTransient(typeof(IMailService), GetServiceProviderTypeByName("ServiceProviders:MailService"));

      string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
      if (connectionString == null)
      {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        services.AddDbContext<TradingCardsWikiContext>(options => options.UseSqlite(connection), ServiceLifetime.Transient);
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection));
      }
      else
      {
        services.AddDbContext<TradingCardsWikiContext>(options => options.UseSqlServer(connectionString), ServiceLifetime.Transient);
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
      }

      var secret = Configuration["Jwt:Secret"];
      var key = Encoding.ASCII.GetBytes(secret);
      services.AddAuthentication(x =>
      {
        x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
      }).AddJwtBearer((jwtBearerOptions) =>
      {
        jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters
        {
          IssuerSigningKey = new SymmetricSecurityKey(key),
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidIssuer = Configuration["Jwt:Issuer"],
          ValidAudience = Configuration["Jwt:Issuer"],
          ValidateLifetime = true,
          ClockSkew = TimeSpan.Zero
        };
      });

      string rightsCustomClaimType = Configuration["RightsCustomClaimType"];

      // Add a policy for every right in the system.  Ensure the policy also allows for the administrator role.
      services.AddAuthorization(config =>
      {
        foreach (GetRight right in RightsModule.GetAllRights())
          config.AddPolicy(right.Name, policy => policy.RequireAssertion(_context => 
            _context.User.HasClaim(rightsCustomClaimType, right.Name) || _context.User.IsInRole("administrator"))
          );
      });

      services.AddDefaultIdentity<ApplicationUser>(options =>
      {
        // Password settings.
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
        options.Password.RequiredLength = 7;
        options.Password.RequiredUniqueChars = 1;

        // Lockout settings.
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        // User settings.
        options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        options.User.RequireUniqueEmail = true;

        options.SignIn.RequireConfirmedEmail = false; // We do not require the confirmed email but the user will not have edit rights.
        options.SignIn.RequireConfirmedAccount = false; // This is a newer integration point that we do not need either.
      }).AddRoles<ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>();

      services.AddRazorPages();

      services.ConfigureApplicationCookie(options =>
      {
        // Cookie settings
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(3);

        options.LoginPath = "/Identity/Account/Login";
        options.AccessDeniedPath = "/Identity/Account/AccessDenied";
        options.SlidingExpiration = true;
      });

      services.Configure<MailSettings>(Configuration.GetSection("MailSettings"));
      services.AddControllersWithViews();
      services.AddSwaggerGen(c =>
      {
        c.SwaggerDoc("v1", new OpenApiInfo 
        { 
          Title = "TradingCardsWiki Api", 
          Version = "v1",
          Description = "TradingCards.wiki REST API",
          Contact = new OpenApiContact
          {
            Name = "Marc Johnston",
            Email = "marc-johnston@outlook.com",
            Url = new Uri("https://www.linkedin.com/in/marc-johnston-1168922b"),
          }
        });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
          Name = "Authorization",
          Type = SecuritySchemeType.ApiKey,
          Scheme = "Bearer",
          BearerFormat = "JWT",
          In = ParameterLocation.Header,
          Description = "JWT Authorization header using the Bearer scheme."
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
          {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
          }
        });

        // Set the comments path for the Swagger JSON and UI.
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        c.IncludeXmlComments(xmlPath);
        c.IncludeXmlComments(XmlCommentsUrl);
      });

      services.AddMvc();

      #region SignalR
      services.AddSignalR();
      #endregion

      services.AddRazorPages();

      // In production, the Angular files will be served from this directory
      services.AddSpaStaticFiles(configuration =>
      {
        configuration.RootPath = "ClientApp/dist";
      });
    }

    /// <summary>
    /// Returns the full path and filename for the generated Xml comments documentation.
    /// </summary>
    private string XmlCommentsUrl // THIS WAS IN THE API BUT MOVED TO WWW
    {
      get
      {
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        return xmlPath;
      }
    }

    /// <summary>
    /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    /// </summary>
    /// <param name="app"></param>
    /// <param name="env"></param>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
      if (env.IsDevelopment())
      {
        app.UseDeveloperExceptionPage();
      }
      else
      {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
      }

      app.UseHttpsRedirection();
      app.UseStaticFiles();
      if (!env.IsDevelopment())
      {
        app.UseSpaStaticFiles();
      }

      // Enable middleware to serve generated Swagger as a JSON endpoint.
      app.UseSwagger();

      // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
      // specifying the Swagger JSON endpoint.
      app.UseSwaggerUI(c =>
      {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TradingCards.wiki API V1");
      });
      
      app.UseRouting();

      app.UseAuthentication();
      app.UseAuthorization();
 
 
      app.UseEndpoints(endpoints =>
      {
        endpoints.MapControllerRoute(
                  name: "default",
                  pattern: "{controller}/{action=Index}/{id?}");
        endpoints.MapHub<SignalRMessageHub>("/hub");
        endpoints.MapRazorPages();
      });

      app.UseSpa(spa =>
      {
        // To learn more about options for serving an Angular SPA from ASP.NET Core,
        // see https://go.microsoft.com/fwlink/?linkid=864501

        spa.Options.SourcePath = "ClientApp";

        if (env.IsDevelopment())
        {
          spa.UseAngularCliServer(npmScript: "start");
        }
      });
    }
  }
}

