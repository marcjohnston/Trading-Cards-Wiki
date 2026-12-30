namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details for a contact form to send to administrators.
  /// </summary>
  public class PostAlert
  {
    /// <summary>
    /// Specify the name of the person sending the message.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Specify the return email address of the person sending the message.
    /// </summary>
    public string EmailAddress { get; set; } = default!;

    /// <summary>
    /// Specify the comments to send.
    /// </summary>
    public string Comments { get; set; } = default!;
  }
}
