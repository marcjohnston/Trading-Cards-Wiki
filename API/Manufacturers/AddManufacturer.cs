namespace TradingCardsWiki.Providers.Manufacturers
{
  /// <summary>
  /// Represents a new manufacturer to be created.
  /// </summary>
  public class AddManufacturer
  {
    /// <summary>
    /// The name of the new manufacturer.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Specify the name of the person managing the manufacturer.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;
  }
}
