using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details and grades of the cards that the owner has on-hand.
  /// </summary>
  public class GetChecklist
  {
    /// <summary>
    /// Represents the users' asking price for the card.
    /// </summary>
    public decimal? AskValue { get; set; } = default!;

    /// <summary>
    /// Represents how much the user paid for the card.
    /// </summary>
    public decimal? Cost { get; set; } = default!;

    /// <summary>
    /// Represents the grade of the users' card.
    /// </summary>
    public string? Grade { get; set; } = default!;

    /// <summary>
    /// Represents the identifier for the lot of cards.
    /// </summary>
    public string LotName { get; set; } = default!;

    /// <summary>
    /// Represents any additional notes for the lot of cards.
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
