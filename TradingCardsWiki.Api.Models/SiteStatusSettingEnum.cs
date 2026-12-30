namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the site-status.
  /// </summary>
  public enum SiteStatusEnum
  {
    /// <summary>
    /// Represents that the site is in administrative mode only.
    /// </summary>
    AdministrationOnly = 0,

    /// <summary>
    /// Represents that the site is in public mode.
    /// </summary>
    Public = 1,

    /// <summary>
    /// Represents that the site is in read-only mode.
    /// </summary>
    ReadOnly = 2
  }
}
