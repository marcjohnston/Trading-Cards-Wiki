namespace TradingCardsWiki.Providers.CardSizes
{
  /// <summary>
  /// Represents a card-size.
  /// </summary>
  public class CardSizeDetails
  {
    /// <summary>
    /// Returns the unique identifier associated to the card-size.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the height (in inches) of the card.
    /// </summary>
    public double HeightInInches { get; set; } = default!;

    /// <summary>
    /// Returns the username of the owner.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Returns the width (in inches) of the card.
    /// </summary>
    public double WidthInInches { get; set; } = default!;

    /// <summary>
    /// Returns a "title" description of the card-size.  This title is often in the format of w"xh" and may include an orientation label.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
