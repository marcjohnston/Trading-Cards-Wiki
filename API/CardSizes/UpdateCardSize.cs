namespace TradingCardsWiki.Providers.CardSizes
{
  /// <summary>
  /// Represents updates to a card-size.
  /// </summary>
  public class UpdateCardSize
  {
    /// <summary>
    /// Specify the unique identifier for the card-size to be updated.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Specify the name of the person managing the card-size.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Specify the new title for the card-size.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Specify the new height (in inches) for the card-size.
    /// </summary>
    public double HeightInInches { get; set; } = default!;

    /// <summary>
    /// Specify the new width (in inches) for the card-size.
    /// </summary>
    public double WidthInInches { get; set; } = default!;
  }
}
