using System;

namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Represents the details for a single card belonging to a user.
  /// </summary>
  public class ChecklistDetail
  {
    /// <summary>
    /// Returns the value of the card the user would ask for.
    /// </summary>
    public decimal? AskValue { get; set; } = default!;

    /// <summary>
    /// Returns the amount the user paid for the card.
    /// </summary>
    public decimal? Cost { get; set; } = default!;

    /// <summary>
    /// Returns the grade of the card the user has.
    /// </summary>
    public string? Grade { get; set; } = default!;

    /// <summary>
    /// Returns the identifier for the lot of cardss.
    /// </summary>
    public string LotName { get; set; } = default!;

    /// <summary>
    /// Returns any additional notes for the lot of cards.
    /// </summary>
    public string? Notes { get; set; } = default!;

    /// <summary>
    /// Returns the date the user purchased the card.
    /// </summary>
    public DateTime? PurchaseDate { get; set; } = default!;

    /// <summary>
    /// Returns the number of cards the user has of this grade.
    /// </summary>
    public int Quantity { get; set; } = default!;
  }
}
