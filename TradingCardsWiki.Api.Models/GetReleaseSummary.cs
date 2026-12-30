namespace TradingCardsWiki.Api.Models
{
  public class GetReleaseSummary
  {
    /// <summary>
    /// Returns the number of actual cards in the release.  Does not represent the number of cards released by the manufacturer.
    /// </summary>
    public int CardCount { get; set; } = default!;

    /// <summary>
    /// Returns the number of card-sets associated to the release.
    /// </summary>
    public int CardSetCount { get; set; } = default!;

    /// <summary>
    /// Returns the card-set comments.
    /// </summary>
    public string Comments { get; set; } = default!;

    /// <summary>
    /// Returns the day of the month the manufacturer released the cards or null, if unknown.
    /// </summary>
    public int? Day { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier of the card-set.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the total number of images associated to the card-set including those not associated to a card-face.
    /// </summary>
    public int ImageCount { get; set; } = default!;
    /// <summary>
    /// Returns the manufacturer of the release.
    /// </summary>
    public GetManufacturerDetails? Manufacturer { get; set; } = default!;

    /// <summary>
    /// Returns the month the manufacturer released the card-set or null, if unknown.
    /// </summary>
    public int? Month { get; set; } = default!;

    /// <summary>
    /// Returns the title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Returns the year the manufacturer released the card-set or null, if unknown.
    /// </summary>
    public int? Year { get; set; } = default!;
  }
}
