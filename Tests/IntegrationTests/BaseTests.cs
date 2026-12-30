using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Identity;
using TradingCardsWiki.www.DbContext;
using TradingCardsWiki.Database.Entities;
using TradingCardsWiki.Api;
using System;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.MailServices;
using System.Net;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.Http.Connections;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace TradingCardsWiki.Tests
{
  public class BaseTests
  {
    #region Test Server Startup
    protected const string AdministratorEmailAddress = "administrator@tradingcards.wiki";
    protected const string AdministratorUserName = "admin";
    protected const string AdministratorPassword = "Default1!";
    protected const string AdministrativeRoleName = "administrator";
    protected IHost? Host = null; // When the server is started, the Host becomes available.

    private HttpClient Client { get; set; } = default!;
    protected string? JWT { get; set; } = default!;

    private void AddDefaultBitmapFormats(TradingCardsWikiContext context)
    {
      context.BitmapFormats.Add(new BitmapFormat()
      {
        BitmapFormatNames = new BitmapFormatName[]
        {
            new BitmapFormatName()
            {
              Name = "Raw"
            }
        },
        Description = "",
      });
      context.BitmapFormats.Add(new BitmapFormat()
      {
        BitmapFormatNames = new BitmapFormatName[]
        {
            new BitmapFormatName()
            {
              Name = "RawPoster"
            }
        },
        Description = "",
        WidthInPixels = 300
      });
      context.BitmapFormats.Add(new BitmapFormat()
      {
        BitmapFormatNames = new BitmapFormatName[]
        {
            new BitmapFormatName()
            {
              Name = "T"
            },
            new BitmapFormatName()
            {
              Name = "Thumbnail"
            },
            new BitmapFormatName()
            {
              Name = "THN"
            }
        },
        Description = "",
        WidthInPixels = 75
      });
      context.SaveChanges();
    }

    private async Task CreateAdministratorAccountAsync(IHost host)
    {
      // Create an administrator role.
      using (RoleManager<ApplicationRole> roleManager = (RoleManager<ApplicationRole>)host.Services.GetService(typeof(RoleManager<ApplicationRole>)))
      {
        IdentityResult result = await roleManager.CreateAsync(new ApplicationRole()
        {
          Name = AdministrativeRoleName
        });
        if (result != IdentityResult.Success)
          throw new Exception("Unable to add adminisrator role.");
      }

      // Create the administrator user.
      using (UserManager<ApplicationUser> userManager = (UserManager<ApplicationUser>)host.Services.GetService(typeof(UserManager<ApplicationUser>)))
      {
        // Add the default admin user.
        // Create a user to add to the ASP.NET Core Identity.
        ApplicationUser newUser = new ApplicationUser()
        {
          UserName = AdministratorUserName,
          Email = AdministratorEmailAddress
        };

        IdentityResult result = await userManager.CreateAsync(newUser, AdministratorPassword);
        if (result != IdentityResult.Success)
          throw new System.Exception("Unable to add administrator user.");

        await userManager.AddToRoleAsync(newUser, AdministrativeRoleName);
      }
    }

    /// <summary>
    /// Helper to perform the following steps:
    /// 1. Start the minimum server (StartServer)
    /// 2. Login the administrator
    /// 3. Update the site status to Public
    /// 4. Logout the administrator
    /// </summary>
    /// <returns></returns>
    protected async Task<TradingCardsWikiAdministrativeClient> StartPublicServer()
    {
      TradingCardsWikiAdministrativeClient client = await StartServer();

      // Login the administrator.
      await LoginAdministratorAsync(client);

      // Create a "contributor" role.  This role is required for verified accounts.
      await client.PostRoleAsync(new PostRole()
      {
        Name = "contributor"
      });
      await client.PutRoleAsync("contributor", new PutRole()
      {
        Name = "contributor",
        EmailAddresses = new string[] { },
        Rights = new string[]
        {
          "PutCardSet",
          "PostCardSetImage",
          "DeskewImage",
          "RestoreImage",
          "RotateImageClockwise",
          "RotateImageCounterClockwise",
          "RotateImage180",
          "AutoOrientImage",
          "RecognizeImageText",
          "PutImage",
          "PutRelease",
          "PostCardSize",
          "PutCardSize",
          "DeleteCardSize",
          "PostCardSet",
          "DeleteCardSet",
          "PostGenre",
          "PutGenre",
          "DeleteGenre",
          "PostManufacturer",
          "PutManufacturer",
          "DeleteManufacturer",
          "DeleteRelease",
          "PostRelease",
          "PutChecklist"
        }
      });

      // Update the status to Open
      await client.PutStatusAsync(SiteStatusEnum.Public);

      client.Logout();

      return client;
    }

    public HubConnection? hubConnection; // This is the current user signal-r hub

    /// <summary>
    /// Helper to start the TradingCards.Wiki server in it's absolute minimum state using the following process:
    /// 1. Runs the Startup with the appsettings.json from this testing project,
    /// 2. Creates an administrator account in the database.
    /// 3. Adds default bitmap formats to the database.
    /// </summary>
    /// <returns></returns>
    protected async Task<TradingCardsWikiAdministrativeClient> StartServer()
    {
      var hostBuilder = new HostBuilder().ConfigureHostConfiguration(configHost =>
      {
        configHost.AddJsonFile("appsettings.json");
      }).ConfigureWebHost(webHost =>
      {
        // Add TestServer
        webHost.UseTestServer();

        // Specify the environment
        webHost.UseEnvironment("Production");

        webHost.UseStartup<www.Startup>();
      });

      // Create and start up the host.  This will run the ConfigureServices in the Starup.cs.
      Host = await hostBuilder.StartAsync();

      // Instantiate an instance of the database and generate an empty schema.
      // host.Services.
      using (var context = (TradingCardsWikiContext)Host.Services.GetService(typeof(TradingCardsWikiContext)))
      {
        // Create the database.
        context.Database.EnsureCreated();

        AddDefaultBitmapFormats(context);
      }

      await CreateAdministratorAccountAsync(Host);

      Client = Host.GetTestClient();
      return AttachClient();
    }

    /// <summary>
    /// Returns a new instance of a TradingCardsWikiClient attached to the client.
    /// </summary>
    /// <returns></returns>
    protected TradingCardsWikiAdministrativeClient AttachClient()
    {
      // Create and return a client object
      return new TradingCardsWikiAdministrativeClient(Client, Client.BaseAddress.ToString());
    }
    #endregion 

    #region Test Case Helpers
    /// <summary>
    /// Calls the TradingCardsWiki.ConnectViaSignalR using the TestServer transport.
    /// </summary>
    /// <param name="client"></param>
    /// <returns></returns>
    protected async Task<bool> ConnectViaSignalRAsync(TradingCardsWikiClient client)
    {
      return await client.ConnectAsync((options) =>
      {
        TestServer testServer = Host.GetTestServer();
        options.Transports = HttpTransportType.LongPolling;
        options.HttpMessageHandlerFactory = _ => testServer.CreateHandler();
      });
    }
    /// <summary>
    /// Logs in the administrator.  Provided as a helper because the administrative credentials apply only to the Sqlite database.
    /// </summary>
    /// <param name="client"></param>
    /// <returns></returns>
    protected async Task LoginAdministratorAsync(TradingCardsWikiClient client)
    {
      await client.LoginAsync(AdministratorEmailAddress, AdministratorPassword);
    }

    public async Task AssertExceptionAsync<T>(string name, Func<Task> handleRequest) where T : Exception
    {
      try
      {
        await handleRequest();
        Assert.Fail($"The expected exception was not thrown while testing {name}.");
      }
      catch (T)
      {
      }
      catch (Exception ex)
      {
        Assert.Fail($"An unexpected exception of {ex.GetType().Name} with a message of '{ex.Message}' was thrown when an exception of {typeof(T).Name} was expected while testing {name}.");
      }
    }

    public async Task AssertOkAsync(string name, Func<Task> handleRequest)
    {
      try
      {
        await handleRequest();
      }
      catch (Exception ex)
      {
        Assert.Fail($"An unexpected exception of type {ex.GetType().Name} with a message of '{ex.Message}' was thrown while testing {name}.");
      }
    }
    public async Task<T> AssertOkAsync<T>(string name, Func<Task<T>> handleRequest)
    {
      try
      {
        T returnValue = await handleRequest();
        return returnValue;
      }
      catch (Exception ex)
      {
        Assert.Fail($"An unexpected exception of type {ex.GetType().Name} with a message of '{ex.Message}' was thrown while testing {name}.");
        throw ex;
      }
    }


    protected async Task<MailMessage[]> InterceptMailMessages(Func<Task> handleRequest)
    {
      MailMessageInterceptor mailMessageInterceptor = new MailMessageInterceptor();

      FakeMailService.MailMessageReceived += mailMessageInterceptor.MailMessageReceivedHandler;
      await handleRequest();
      FakeMailService.MailMessageReceived -= mailMessageInterceptor.MailMessageReceivedHandler;
      return mailMessageInterceptor.MailMessageReceived.ToArray();
    }

    protected string ExtractMailToken(string body)
    {
      return WebUtility.UrlDecode(body.Split("&")[0].Split("=")[1]);
    }
    #endregion

    #region Sample Models
    protected const string SamplePngImageDataUrl = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAANwAAADcCAYAAAAbWs+BAAAABmJLR0QA/wD/AP+gvaeTAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAB3RJTUUH4gIUARQAHY8+4wAAApBJREFUeNrt3cFqAjEUhlEjvv8rXzciiiBGk/He5JxdN2U649dY+KmnEwAAAAAv2uMXEeGOwERntwAEB4IDBAeCAwQHggPBAYIDwQGCA8GB4ADBgeAAwYHgAMGB4EBwgOCgpkuKq2it/r8Li2hbvGKqP6s/PycnHHv9YvSWEgQHCA4EBwgOBAeCAwQHggMEByXM+QRUE6D3suwuPafDn5MTDg50KXnVPSdxa54y/oYDwQGCA8EBggPBAYIDwYHggBE+X5rY3Y3Tey97Nn2eU+rnlGfaZa6Ft5SA4EBwgOBAcCA4QHAgOEBwIDjgZu60y1xrDPtIJxwgOBAcIDgQHAgOEBwIDhAcCA4EBwgOBAcIDgQHCA4EB4IDBAeCAwQHggPBAYIDwQGCA8GB4ADBgeAAwYHgAMGB4GADcz9y2McIgxMOBAeCAwQHggMEB4IDwQGCA8EBggPBATdP6+KIGPRdW7i1LCFi6ALfCQfeUoLgAMGB4ADBgeBAcIDgQHCA4CCdOVvK7quwveQgg7eRTjjwlhIQHAgOBAcIDgQHCA4EB4IDBAfl5dhSdl+17SX3F22rdLlOOBAcCA4QHAgOEBwIDgQHCA4EBwgO0qm5pez6Ce0uSym2jXTCgeAAwYHgQHCA4EBwgOBAcCA4QHBQ3vpbyu47Yns51OLbSCccCA4QHAgOBAcIDgQHCA4EB4ID5jDt+vkObjgFM9dywoHgAMGB4EBwgOBAcIDgQHAgOEBwsA5bysPveMLtpW2kEw4EBwgOBAcIDgQHggMEB4IDBAeCg33ZUqZ/Ql9sL20jnXCA4EBwIDhAcCA4QHAgOBAcIDgQHNOZai3DlhKccCA4QHAgOEBwIDgQHCA4AAAAAGA1VyxaWIohrgXFAAAAAElFTkSuQmCC";
    protected const string SampleWebPImageDataUrl = "data:image/webp;base64,UklGRmACAABXRUJQVlA4WAoAAAAQAAAAMQAAMQAAQUxQSDoBAAARkHPbtrE957Nt2933lbZt26zM2Haq/AUbna2KnW0np7h8TtRGxATAf6hV+tjW3csbfFW86pbt2jaeZa2l8xJyn2z2k/Fe9xC51/pNlVJeouxK0QLKvs1WmEXF246M9WVUXCE1jcqP3ADsH6DyMols1HgN4CxqLBHd1oGjvajzvqAFtX79qgX7OI6H9Og+7cnkvqb0uZwZQ9KzzCZaW5gdtHYyG2htYmZpLWHaaA0wKY8ovcpl3E9SOuPPwAKl1cCNp5TIgxN0zoCwgE6VCPZSOQ6SHm9pfAmQgSIaNSA/RGEcVGeMWwrqs0YtB52jxkyB3joj2kF3mr580B/xSs/7WDDS/qaOO65g8CG102D8DpU9QHFMbh5o1su0AdV0UT7QjfvE/EgAyn5PEF+FAm2nt988gXp2Pvz3AlZQOCAAAQAAkAgAnQEqMgAyAD51LJRGpKKiITP7PACQDolmAMgeE0AP7Xgvth/6rgmfrD4wB6OX+ZApxy/omWPONSGqmBCOYIal1Yr8saKTXige+YAA/u6EgX1MNH332V2vornV4sR3ojnGTJldGH/HwjdHX/Jt1/2au/7/QXZ5u5b/Jf6kf8Xrml8f+23/7GBf1cU+/8Cc9Nsj2PUNvWzpC2sqn9lcYJ5U+68iMCgEckFmqt9f/eKau6wsklwenkjdcfs8IM+fLRZAHYFgdPCUR9ZSCfX/PAHj/ikxH/AjEt/gDPg/qAk/g/l05HsL06AsIG/JPToCt5/5rELdQOWuT+IbeiAAAA==";
    protected const string SampleGifImageDataUrl = "data:image/gif;base64,R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==";
    protected const string SampleJpegImageDataUrl = "data:image/jpeg;base64,/9j/2wBDAAMCAgICAgMCAgIDAwMDBAYEBAQEBAgGBgUGCQgKCgkICQkKDA8MCgsOCwkJDRENDg8QEBEQCgwSExIQEw8QEBD/yQALCAABAAEBAREA/8wABgAQEAX/2gAIAQEAAD8A0s8g/9k=";
    protected const string SampleTiffImageDataUrl = "data:image/tiff;base64,SUkqAAoAAAAAAAUAAAEDAAEAAAABAAAAAQEDAAEAAAABAAAAAwEDAAEAAAABAAAAEQEEAAEAAAAIAAAAFwEEAAEAAAABAAAA";

    protected PutCardSet SamplePutCardSet(string title, int frontImageId, int backImageId)
    {
      return new PutCardSet()
      {
        Cards = new PutCard[] 
        {
          new PutCard
          {
            BackFace = new PutCardFace
            {
              Images = new PutImage[]
              {
                new PutImage
                {
                  Id = frontImageId
                }
              }
            },
            FrontFace = new PutCardFace
            {
              Images = new PutImage[]
              {
                new PutImage
                {
                  Id = backImageId
                }
              }
            }
          }
        },
        Title = title
      };
    }

    protected PostRelease SamplePostRelease = new PostRelease()
    {
      Title = "Post Release",
      Comments = ""
    };

    protected PutRelease SamplePutRelease = new PutRelease()
    {
      Title = "Put Release",
      Comments = ""
    };

    protected PutChecklist[] Quantity1PutChecklists = new PutChecklist[]
    {
      new PutChecklist()
      {
        Quantity = 1
      }
    };

    protected PostCardSize PortraitPostCardSize = new PostCardSize()
    {
      HeightInInches = 3.5,
      Title = "Portrait",
      WidthInInches = 2.5
    };

    protected PutCardSize PortraitPutCardSize = new PutCardSize()
    {
      HeightInInches = 3.5,
      Title = "Portrait",
      WidthInInches = 2.5
    };

    protected PostGenre StarWarsPostGenre = new PostGenre()
    {
      Title = "Post Star Wars"
    };

    protected PutGenre StarWarsPutGenre = new PutGenre()
    {
      Title = "Put Star Wars"
    };

    protected PostManufacturer ToppsPostManufacturer = new PostManufacturer()
    {
      Name = "Topps"
    };

    protected PutManufacturer ToppsPutManufacturer = new PutManufacturer()
    {
      Name = "Topps"
    };

    protected PostImage SamplePngPostImage = new PostImage()
    {
      Filename = "",
      DataUrl = SamplePngImageDataUrl
    };

    protected PostRole SamplePostRole = new PostRole()
    {
      Name = "Post Role"
    };

    protected PutRole SamplePutRole = new PutRole()
    {
      Name = "Put Role"
    };

    protected PutSetting TestPutSetting = new PutSetting()
    {
      DataType = SettingDataTypeEnum.String,
      StringValue = "Test Value"
    };

    protected const string MarcEmailAddress = "marc-johnston@outlook.com";
    protected const string MarcInitialPassword = "TestPwd1!";
    protected const string MarcNewPassword = "NewTestPwd1!";

    protected ChangePassword MarcChangePassword = new ChangePassword()
    {
      CurrentPassword = MarcInitialPassword,
      NewPassword = MarcNewPassword
    };

    protected PostAccountEmail SamplePostAccountEmail = new PostAccountEmail();

    protected PostAccount MarcPostAccount = new PostAccount()
    {
      EmailAddress = MarcEmailAddress,
      Password = MarcInitialPassword,
      Username = "marcjohnston"
    };

    protected PostAlert SamplePostAlert = new PostAlert()
    {
      EmailAddress = MarcEmailAddress,
      Comments = "Test Alert",
      Name = "Marc Johnston"
    };

    protected PostAccount TestPostAccount = new PostAccount()
    {
      EmailAddress = "testuser@outlook.com",
      Password = "Christmas2013.",
      Username = "testuser"
    };
    #endregion
  }
}
