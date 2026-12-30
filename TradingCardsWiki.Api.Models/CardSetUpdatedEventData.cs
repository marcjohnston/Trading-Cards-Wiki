namespace TradingCardsWiki.Api.Models
{
  public class CardSetUpdatedEventData : IEventData
  { 
    public GetCardSetDetails CardSet { get; set; } = default!;
    public string CardSetGuid { get; set; } = default!;
  }
}
