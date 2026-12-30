using System;

namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Represents the specific details of the card(s) that the user has on-hand for a specific lot and card.
  /// </summary>
  public class UpdateChecklist
  {
    /// <summary>
    /// Specify the asking/desired/perceived value of the cards.  Leave null, to indicate that the value is unknown.
    /// </summary>
    public decimal? AskValue { get; set; } = default!;

    /// <summary>
    /// Specify the amount paid for the card.  Leave null, to indicate that the amount is unknown.
    /// </summary>
    public decimal? Cost { get; set; } = default!;

    /// <summary>
    /// Specify the grade of the card.  Leave null, to indicate that the grade is unknown.
    /// </summary>
    public string? Grade { get; set; } = default!;

    /// <summary>
    /// Specify a name for the lot.
    /// </summary>
    public string LotName { get; set; } = default!;

    /// <summary>
    /// Specify any additional notes for the lot.  Leave null, to indicate that the amount is unknown.
    /// </summary>
    public string? Notes { get; set; } = default!;

    /// <summary>
    /// Specify the date of purchase.  Leave null, to indicate that the date is unknown.
    /// </summary>
    public DateTime? PurchaseDate { get; set; } = default!;

    /// <summary>
    /// Specify the quantity on-hand of the card at the same grade.
    /// </summary>
    public int Quantity { get; set; } = default!;

  }
}
