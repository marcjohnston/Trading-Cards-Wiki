namespace TradingCardsWiki.Api.Models
{
  public class MonitorRemovedEventData : IEventData
  {
    public string ConnectionId{ get; set; } = default!;
  }
}
