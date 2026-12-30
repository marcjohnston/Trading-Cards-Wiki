namespace TradingCardsWiki.Providers.Manufacturers
{
  /// <summary>
  /// Returns details about a manufacturer.
  /// </summary>
  public class ManufacturerDetails
  {
    /// <summary>
    /// Returns the manufacturer ID.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Returns the name of the manufacturer.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Returns the name of the person managing the manufacturer.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

  }
}
