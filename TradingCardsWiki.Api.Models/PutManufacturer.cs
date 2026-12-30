namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details of a manufacturer to be updated.
  /// </summary>
  public class PutManufacturer
  {
    /// <summary>
    /// The new name of the manufacturer.
    /// </summary>
    public string Name { get; set; } = default!;
  }
}
