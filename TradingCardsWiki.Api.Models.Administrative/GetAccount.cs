using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details of a user returned from the database.
  /// </summary>
  public class GetAccount
  {
    /// <summary>
    /// Returns the email address associated to the account.
    /// </summary>
    public string EmailAddress { get; set; } = default!;

    /// <summary>
    /// Returns true, if the account email address was verified; false, otherwise.
    /// </summary>
    public bool EmailConfirmed { get; set; } = default!;

    /// <summary>
    /// Returns true, if the account is locked-out; false, otherwise.
    /// </summary>
    public bool LockedOutEnabled { get; set; } = default!;

    /// <summary>
    /// Returns the date and time, in UTC, for when the account lockout ends.  A value in the past means the account is not locked out.
    /// </summary>
    public DateTimeOffset? LockedOutEnd { get; set; } = default!;

    /// <summary>
    /// Returns the roles for which the account belongs to.
    /// </summary>
    public string[] Roles { get; set; } = default!;

    /// <summary>
    /// Returns additional rights manually added to the account.
    /// </summary>
    public string[] Rights { get; set; } = default!;

    /// <summary>
    /// Returns all of the rights automatically assigned to the account via the assigned roles.
    /// </summary>
    public string[] RoleRights { get; set; } = default!;

    /// <summary>
    /// Returns the username assigned to the account.
    /// </summary>
    public string UserName { get; set; } = default!;
  }
}
