namespace TradingCardsWiki.Api.Models
{
  public class GetRole
  {
    public string Name { get; set; } = default!;
    public string[] Rights { get; set; } = default!;
    public string[] EmailAddresses { get; set; } = default!;
  }
}
