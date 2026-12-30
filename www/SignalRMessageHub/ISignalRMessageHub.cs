using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.www.Hubs
{
  /// <summary>
  /// Represents an interface used to define the notifications that the signal-r hub sends to a client.
  /// </summary>
  public interface ISignalRMessageHub
  {
    /// <summary>
    /// Sends a notification that a session was added.
    /// </summary>
    /// <param name="sessionId">The ID of the session that was added.</param>
    /// <returns></returns>
    Task SessionAdded(string sessionId);

    /// <summary>
    /// Sends a notification that a session was removed.
    /// </summary>
    /// <param name="sessionId">The ID of the session that was removed.</param>
    /// <returns></returns>
    Task SessionRemoved(string sessionId);

    /// <summary>
    /// Sends a notification that a card-set was updated.
    /// </summary>
    /// <param name="getCardSetDetails">The modified card-set that was updated.</param>
    /// <returns></returns>
    Task CardSetUpdated(GetCardSetDetails getCardSetDetails);

    /// <summary>
    /// Sends a notification that a card-set was deleted.
    /// </summary>
    /// <param name="cardSetId">The ID of the card-set that was deleted.</param>
    /// <returns></returns>
    Task CardSetDeleted(string cardSetGuid);

    /// <summary>
    /// Sends a notification that an image was updated.
    /// </summary>
    /// <param name="imageId">The ID of the image that was updated.</param>
    /// <returns></returns>
    Task ImageUpdated(int imageId);

    /// <summary>
    /// Sends a notification that an account was added.
    /// </summary>
    /// <param name="account">The user that was added.</param>
    /// <returns></returns>
    Task AccountAdded(GetAccount account);

    /// <summary>
    /// Sends a notification that an account was deleted.
    /// </summary>
    /// <param name="emailAddress">The email address of the user that was deleted.</param>
    /// <returns></returns>
    Task AccountDeleted(string emailAddress);

    /// <summary>
    /// Sends a notification that an account was updated.
    /// </summary>
    /// <param name="account">The modified user that was updated.</param>
    /// <returns></returns>
    Task AccountUpdated(GetAccount account);

    /// <summary>
    /// Sends a notification that a monitor was added.
    /// </summary>
    /// <param name="monitor">The monitor that was added.</param>
    /// <returns></returns>
    Task MonitorAdded(GetMonitorDetails monitor);

    /// <summary>
    /// Sends a notification that a monitor was removed.
    /// </summary>
    /// <param name="sessionId">The session ID of the monitor that was removed.</param>
    /// <returns></returns>
    Task MonitorRemoved(string sessionId);

    /// <summary>
    /// Sends a notification that a role was added.
    /// </summary>
    /// <param name="role">The role that was added.</param>
    /// <returns></returns>
    Task RoleAdded(GetRole role);

    /// <summary>
    /// Sends a notification that a role was deleted.
    /// </summary>
    /// <param name="name">The name of the role that was deleted.</param>
    /// <returns></returns>
    Task RoleDeleted(string name);

    /// <summary>
    /// Sends a notification that a role was updated.
    /// </summary>
    /// <param name="role">The modified role that was updated.</param>
    /// <returns></returns>
    Task RoleUpdated(GetRole role);

    /// <summary>
    /// Sends a notification that a right was updated.
    /// </summary>
    /// <param name="right">The modified right that was updated.</param>
    /// <returns></returns>
    Task RightUpdated(GetRight right);

    /// <summary>
    /// Sends a notification that a genre was added.
    /// </summary>
    /// <param name="genre">The genre that was added.</param>
    /// <returns></returns>
    Task GenreAdded(GetGenreDetails genre);

    /// <summary>
    /// Sends a notification that a genre was deleted.
    /// </summary>
    /// <param name="id">The ID of the genre that was deleted.</param>
    /// <returns></returns>
    Task GenreDeleted(int id);

    /// <summary>
    /// Sends a notification that a genre was updated.
    /// </summary>
    /// <param name="genre">The modified genre that was updated.</param>
    /// <returns></returns>
    Task GenreUpdated(GetGenreDetails genre);

    /// <summary>
    /// Sends a notification that a card-size was added.
    /// </summary>
    /// <param name="cardSize">The card-size that was added.</param>
    /// <returns></returns>
    Task CardSizeAdded(GetCardSizeDetails cardSize);

    /// <summary>
    /// Sends a notification that a card-size was deleted.
    /// </summary>
    /// <param name="id">The ID of the card-size that was deleted.</param>
    /// <returns></returns>
    Task CardSizeDeleted(int id);

    /// <summary>
    /// Sends a notification that a card-size was updated.
    /// </summary>
    /// <param name="cardSize">The modified card-size that was updated.</param>
    /// <returns></returns>
    Task CardSizeUpdated(GetCardSizeDetails cardSize);

    /// <summary>
    /// Sends a notification that a manufacturer was added.
    /// </summary>
    /// <param name="manufacturer">The manufacturer that was added.</param>
    /// <returns></returns>
    Task ManufacturerAdded(GetManufacturerDetails manufacturer);

    /// <summary>
    /// Sends a notification that a manufacturer was deleted.
    /// </summary>
    /// <param name="id">The ID of the manufacturer that was deleted.</param>
    /// <returns></returns>
    Task ManufacturerDeleted(int id);

    /// <summary>
    /// Sends a notification that a manufacturer was updated.
    /// </summary>d
    /// <param name="manufacturer">The modified manufacturer that was updated.</param>
    /// <returns></returns>
    Task ManufacturerUpdated(GetManufacturerDetails manufacturer);

    /// <summary>
    /// Sends a notification that a setting was updated.
    /// </summary>d
    /// <param name="setting">The modified setting that was updated.</param>
    /// <returns></returns>
    Task SettingUpdated(GetSetting setting);

    /// <summary>
    /// Sends a notification that a the site status was updated.
    /// </summary>d
    /// <param name="siteStatus">The modified status that was updated.</param>
    /// <returns></returns>
    Task StatusUpdated(SiteStatusEnum siteStatus);

    /// <summary>
    /// Sends a notification that a setting was added.
    /// </summary>
    /// <param name="setting">The setting that was added.</param>
    /// <returns></returns>
    Task SettingAdded(GetSetting setting);

    /// <summary>
    /// Sends a notification that a setting was deleted.
    /// </summary>
    /// <param name="name">The ID of the setting that was deleted.</param>
    /// <returns></returns>
    Task SettingDeleted(string name);
  }
}
