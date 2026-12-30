using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the summarized details of a card that includes the users' details.
  /// </summary>
  public class GetCardReleaseDetail
  {
    /// <summary>
    /// Represents the unique identifier of the card.
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Represents the card number.  This card number is specific to the card-set.
    /// </summary>
    public string Number { get; set; } = default!;

    /// <summary>
    /// Represents the title of the card.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Represents the current market value of the card.
    /// </summary>
    public decimal? Value { get; set; } = default!;

    /// <summary>
    /// Represents the date and time that the market value was last obtained.
    /// </summary>
    public DateTime? ValueAsOf { get; set; } = default!;
  }
}
