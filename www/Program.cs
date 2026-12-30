using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace TradingCardsWiki.www
{
  public class Program
  {
    public static void Main(string[] args)
    {
      CreateWebHostBuilder(args).Build().Run();
    }

    public static IWebHostBuilder CreateWebHostBuilder(string[] args) => 
      WebHost.CreateDefaultBuilder(args)
        .ConfigureLogging((ILoggingBuilder _logbuilder) => {
          _logbuilder.ClearProviders();
          _logbuilder.AddEventLog(_settings =>
          {
            _settings.SourceName = "TradingCards.wiki";
          });
        })
        .UseStartup<Startup>();
  }
}
