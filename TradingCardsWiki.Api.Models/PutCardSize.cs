namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the updates for a card-size.
  /// </summary>
  public class PutCardSize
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
    /// Specify the width (in inches) for the card-size.
    /// </summary>
    public double WidthInInches { get; set; } = default!;
  }
}
