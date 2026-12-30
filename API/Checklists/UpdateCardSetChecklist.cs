using TradingCardsWiki.Providers.Checklists;

namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Represents the specific details of the card that applies to the user.
  /// </summary>
  public class UpdateCardSetChecklist
  {
    /// <summary>
    /// Specify the unique identifier for the card-set to update.
    /// </summary>
    public string CardSetGuid { get; set; } = default!;

    /// <summary>
    /// Specify the details for each grade of card the user has on-hand.
    /// </summary>
    public UpdateChecklist[]? Checklists { get; set; } = default!;

    /// <summary>
    /// Specify the username for the owner of the card details to update.
    /// </summary>
    public string UserName { get; set; } = default!;
  }
}
