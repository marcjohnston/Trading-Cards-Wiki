namespace TradingCardsWiki.Providers.CardSizes
{
  /// <summary>
  /// Represents a new card-size.
  /// </summary>
  public class AddCardSize
  {
    /// <summary>
    /// Specify the title of the new card-size.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Specify the height (in inches) for the card-size.
    /// </summary>
    public double HeightInInches { get; set; } = default!;

    /// <summary>
    /// Specify the name of the person managing the card-size.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Specify the width (in inches) for the card-size.
    /// </summary>
    public double WidthInInches { get; set; } = default!;
  }
}
