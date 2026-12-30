namespace TradingCardsWiki.Api.Models
{
  public class PutRole
  {
    /// <summary>
    /// Specify a new name to rename the role; otherwise, set null to keep same name.
    /// </summary>
    public string Name { get; set; } = default!;
    public string[] EmailAddresses { get; set; } = default!;
    public string[] Rights { get; set; } = default!;
  }
}
