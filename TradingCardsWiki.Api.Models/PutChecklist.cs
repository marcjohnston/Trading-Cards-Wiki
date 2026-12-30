using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the specific details of the card that applies to the user.
  /// </summary>
  public class PutChecklist
  {
    /// <summary>
    /// Specify the asking/desired/perceived value of the cards.
    /// </summary>
    public decimal? AskValue { get; set; } = default!;

    /// <summary>
    /// Specify the cost paid for the card.
    /// </summary>
    public decimal? Cost { get; set; } = default!;

    /// <summary>
    /// Specify the grade of the card.
    /// </summary>
    public string? Grade { get; set; } = default!;

    /// <summary>
    /// Specify the name for the lot of cards.
    /// </summary>
    public string LotName { get; set; } = default!;

    /// <summary>
    /// Specify any additional notes for the lot of cards.
    /// </summary>
    public string? Notes { get; set; } = default!;

    /// <summary>
    /// Specify the quantity on-hand of the card at the same grade.
    /// </summary>
    public int Quantity { get; set; } = default!;

    /// <summary>
    /// Returns the date the user purchased the card.
    /// </summary>
    public DateTime? PurchaseDate { get; set; } = default!;
  }
}
