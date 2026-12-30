using System;

namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Represents the specific details of the card that applies to the user.
  /// </summary>
  public class UpdateCardChecklist
  {
    /// <summary>
    /// Specify the unique identifier for the card to update.
    /// </summary>
    public string CardGuid { get; set; } = default!;

    /// <summary>
    /// Specify the details for each grade of card the user has on-hand.
    /// </summary>
    public UpdateChecklist[]? OnHand { get; set; } = default!;

    /// <summary>
    /// Specify the username for the owner of the card details to update.
    /// </summary>
    public string UserName { get; set; } = default!;
  }
}
