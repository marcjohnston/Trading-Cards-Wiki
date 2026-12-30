using System;
using TradingCardsWiki.Providers.Checklists;

namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents the checklist details for a single card.
  /// </summary>
  public class CardReleaseDetail
  {
    /// <summary>
    /// Returns the unique identifier for the card.
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Returns the card number.
    /// </summary>
    public string Number { get; set; } = default!;

    /// <summary>
    /// Returns the title of the card.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Returns the known value of the card.
    /// </summary>
    public decimal? Value { get; set; } = default!;

    /// <summary>
    /// Returns the date for which the value of the card represents.
    /// </summary>
    public DateTime? ValueAsOf { get; set; } = default!;
  }
}
