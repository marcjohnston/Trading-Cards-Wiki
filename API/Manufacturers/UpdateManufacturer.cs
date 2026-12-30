namespace TradingCardsWiki.Providers.Manufacturers
{
  /// <summary>
  /// Represents the details of a manufacturer to be updated.
  /// </summary>
  public class UpdateManufacturer
  {
    /// <summary>
    /// Specifies the ID of the manufacturer to update.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// The new name of the manufacturer.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Specify the name of the person managing the manufacturer.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;
  }
}
