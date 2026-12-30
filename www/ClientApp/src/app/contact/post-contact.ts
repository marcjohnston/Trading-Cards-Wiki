/// <summary>
/// Represents the details for a contact form to send to administrators.
/// </summary>
export class PostContact {
  /// <summary>
  /// Specify the name of the person sending the message.
  /// </summary>
  public name: string;

  /// <summary>
  /// Specify the return email address of the person sending the message.
  /// </summary>
  public emailAddress: string;

  /// <summary>
  /// Specify the comments to send.
  /// </summary>
  public comments: string;
}
