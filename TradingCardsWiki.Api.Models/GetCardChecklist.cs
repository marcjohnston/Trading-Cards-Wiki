using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the checklist details for a single card.
  /// </summary>
  public class GetCardChecklist
  {
    /// <summary>
    /// Returns the unique identifier for the card.
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Returns details for all of the cards that the user has on-hand, per grade; null, if the user has none.
    /// </summary>
    public GetChecklist[]? Checklists { get; set; } = default!;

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
