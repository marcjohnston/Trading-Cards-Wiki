namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Represents how a images of a card-set are distributed amongst the cards when sorted by the filename.
  /// </summary>
  public enum SortOrderEnum
  {
    /// <summary>
    /// Represents a sort where the first image is placed on the front of the first card, the back of the first card and so on for the
    /// second and each subsequent card.
    /// </summary>
    FirstToLastFrontThenBack = 0,

    /// <summary>
    /// Represents a sort where the first image is placed on the back of the first card, the front of the first card and so on for the
    /// second and each subsequent card.
    /// </summary>
    FirstToLastBackThenFront = 1,

    /// <summary>
    /// Represents a sort where the first image is placed on the front of the last card, the back of the last card and so on for the
    /// second-to-last and each subsequent card.
    /// </summary>
    LastToFirstFrontThenBack = 2,

    /// <summary>
    /// Represents a sort where the first image is placed on the back of the last card, the front of the last card and so on for the
    /// second-to-last and each subsequent card.
    /// </summary>
    LastToFirstBackThenFront = 3,

    /// <summary>
    /// Represents a sort where the first image is placed on the front of the first card, the front of the second card and so on for all
    /// fronts, then the back of the first card and so on.
    /// </summary>
    FrontsThenBacksFirstToLast = 4,

    /// <summary>
    /// Represents a sort where the first image is placed on the front of the last card, the front of the second-last card and so on for all
    /// fronts, then the back of the last card and so on.
    /// </summary>
    FrontsThenBacksLastToFirst = 5,

    /// <summary>
    /// Represents a sort where the first image is placed on the back of the first card, the back of the second card and so on for all
    /// backs, then the front of the first card and so on.
    /// </summary>
    BacksThenFrontsFirstToLast = 6,

    /// <summary>
    /// Represents a sort where the first image is placed on the back of the last card, the back of the second-last card and so on for all
    /// backs, then the front of the last card and so on.
    /// </summary>
    BacksThenFrontsLastToFirst = 7
  }
}
