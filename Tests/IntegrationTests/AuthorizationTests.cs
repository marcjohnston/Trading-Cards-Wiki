using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using TradingCardsWiki.Api;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.MailServices;

namespace TradingCardsWiki.Tests.IntegrationTests
{
  /// <summary>
  /// 1. Check that anonymous endpoints "AllowAnonymous" allow anonymous requests.
  /// 2. Check that non-anonymous endpoints "Authorize()" result in unauthorized return codes for anonymous requests.
  /// 3. Check that 
  /// </summary>
  [TestClass]
  public class AuthorizationTests : BaseTests
  {
    /// <summary>
    /// Tests endpoints for the unauthorized status code for anonymous requests.
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task UnauthorizedExceptionTests()
    {
      #region Arrange
      TradingCardsWikiAdministrativeClient client = await StartServer();

      // Login the administrator.
      await LoginAdministratorAsync(client);

      // Update the status to Open
      await client.PutStatusAsync(SiteStatusEnum.Public);

      // Create a setting.
      string settingName = (await client.PutSettingAsync("Test Setting", TestPutSetting)).Name;

      // Create a role.
      string roleName = (await client.PostRoleAsync(SamplePostRole)).Name;

      // Create a card-size.
      int cardSizeId = (await client.PostCardSizeAsync(PortraitPostCardSize)).Id;

      // Create a genre.
      int genreId = (await client.PostGenreAsync(StarWarsPostGenre)).Id;

      // Create a manufacturer.
      int manufacturerId = (await client.PostManufacturerAsync(ToppsPostManufacturer)).Id;

      // Create a release.
      int releaseId = (await client.PostReleaseAsync(SamplePostRelease)).Id;

      // Create a card-set.
      string cardSetGuid = await client.PostCardSetAsync(releaseId);

      // Add a couple images for a card.
      int frontImageId = (await client.PostImageAsync(cardSetGuid, SamplePngPostImage)).Id;
      int backImageId = (await client.PostImageAsync(cardSetGuid, SamplePngPostImage)).Id;

      // Save a card into the card-set.
      GetCardSetDetails getCardSetDetails = await client.PutCardSetAsync(cardSetGuid, SamplePutCardSet("Test Card-set", frontImageId, backImageId));

      // Now log the administrator out so that we can test anonymous requests.
      client.Logout();
      #endregion

      // Card Checklists Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("putCardChecklist", async () => await client.PutCardChecklistAsync(getCardSetDetails.Cards[0].Guid, Quantity1PutChecklists));

      // Card-Sets Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("postCardSet", async () => await client.PostCardSetAsync(releaseId));

      // Card-Set
      await AssertExceptionAsync<UnauthorizedStatusCode>("putCardSet", async () => await client.PutCardSetAsync(cardSetGuid, SamplePutCardSet("Test Card-set", frontImageId, backImageId)));
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteCardSet", async () => await client.DeleteCardSetAsync(cardSetGuid));

      // Card-Set Images Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("postImage", async () => await client.PostImageAsync(cardSetGuid, SamplePngPostImage));

      // Card-Set Checklists Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("putCardSetChecklist", async () => await client.PutCardSetChecklistAsync(cardSetGuid, Quantity1PutChecklists));

      // Card-Sizes Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("postCardSize", async () => await client.PostCardSizeAsync(PortraitPostCardSize));

      // Card-Size
      await AssertExceptionAsync<UnauthorizedStatusCode>("putCardSize", async () => await client.PutCardSizeAsync(cardSizeId, PortraitPutCardSize));
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteCardSize", async () => await client.DeleteCardSizeAsync(cardSizeId));

      // Sessions Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getSessions", async () => await client.GetSessionsAsync());

      // Genres Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("postGenre", async () => await client.PostGenreAsync(StarWarsPostGenre));

      // Genre
      await AssertExceptionAsync<UnauthorizedStatusCode>("putGenre", async () => await client.PutGenreAsync(genreId, StarWarsPutGenre));
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteGenre", async () => await client.DeleteGenreAsync(genreId));

      // Image Bitmap

      // Image Details

      // Image
      await AssertExceptionAsync<UnauthorizedStatusCode>("copyImage", async () => await client.CopyImageAsync(frontImageId, new CopyImage { CardSetGuid = cardSetGuid }));

      // Image Text
      await AssertExceptionAsync<UnauthorizedStatusCode>("getImageText", async () => await client.GetImageTextAsync(frontImageId));

      // Oriented Image
      await AssertExceptionAsync<UnauthorizedStatusCode>("getOrientedImage", async () => await client.GetOrientedImageAsync(frontImageId));

      // Clockwise Rotated Image
      await AssertExceptionAsync<UnauthorizedStatusCode>("getRotatedClockwiseImage", async () => await client.GetRotatedClockwiseImageAsync(frontImageId));

      // Counter-clockwise Rotated Image
      await AssertExceptionAsync<UnauthorizedStatusCode>("getRotatedCounterClockwiseImage", async () => await client.GetRotatedCounterClockwiseImageAsync(frontImageId));

      // 180 Degree Rotated Image
      await AssertExceptionAsync<UnauthorizedStatusCode>("getRotated180Image", async () => await client.GetRotated180ImageAsync(frontImageId));

      // Raw Image
      await AssertExceptionAsync<UnauthorizedStatusCode>("getRawImage", async () => await client.GetRawImageAsync(frontImageId));

      // Manufacturers Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("postManufacturer", async () => await client.PostManufacturerAsync(ToppsPostManufacturer));

      // Manufacturer
      await AssertExceptionAsync<UnauthorizedStatusCode>("putManufacturer", async () => await client.PutManufacturerAsync(manufacturerId, ToppsPutManufacturer));
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteManufacturer", async () => await client.DeleteManufacturerAsync(manufacturerId));

      // Monitors Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getMonitors", async () => await client.GetMonitorsAsync());

      // Releases Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("postRelease", async () => await client.PostReleaseAsync(SamplePostRelease));

      // Release
      await AssertExceptionAsync<UnauthorizedStatusCode>("putRelease", async () => await client.PutReleaseAsync(releaseId, SamplePutRelease));
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteRelease", async () => await client.DeleteReleaseAsync(releaseId));

      // Release Checklists Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getReleaseChecklists", async () => await client.GetReleaseChecklistsAsync(releaseId));

      // Rights Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getRights", async () => await client.GetRightsAsync());

      // Roles Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getRoles", async () => await client.GetRolesAsync());
      await AssertExceptionAsync<UnauthorizedStatusCode>("postRole", async () => await client.PostRoleAsync(SamplePostRole));

      // Role
      await AssertExceptionAsync<UnauthorizedStatusCode>("putRole", async () => await client.PutRoleAsync(roleName, SamplePutRole));
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteRole", async () => await client.DeleteRoleAsync(roleName));

      // Settings Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getSettings", async () => await client.GetSettingsAsync());

      // Setting
      await AssertExceptionAsync<UnauthorizedStatusCode>("getSetting", async () => await client.GetSettingAsync(settingName));
      await AssertExceptionAsync<UnauthorizedStatusCode>("putSetting", async () => await client.PutSettingAsync(settingName, TestPutSetting));

      // Status
      await AssertExceptionAsync<UnauthorizedStatusCode>("putStatus", async () => await client.PutStatusAsync(SiteStatusEnum.AdministrationOnly));

      // Alerts

      // Accounts Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getAccounts", async () => await client.GetAccountsAsync());

      // Account
      await AssertExceptionAsync<UnauthorizedStatusCode>("deleteAccount", async () => await client.DeleteAccountAsync(MarcEmailAddress));

      // Account Outbox
      await AssertExceptionAsync<UnauthorizedStatusCode>("postAccountEmail", async () => await client.PostAccountEmailAsync(MarcEmailAddress, SamplePostAccountEmail));

      // Account Password
      await AssertExceptionAsync<UnauthorizedStatusCode>("changePassword", async () => await client.ChangePasswordAsync(MarcEmailAddress, MarcChangePassword));

      // Account Roles Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getAccountRoles", async () => await client.GetAccountRolesAsync(MarcEmailAddress));
      await AssertExceptionAsync<UnauthorizedStatusCode>("putAccountRoles", async () => await client.PutAccountRolesAsync(MarcEmailAddress, new string[] {}));

      // Account Rights Collection
      await AssertExceptionAsync<UnauthorizedStatusCode>("getAccountRights", async () => await client.GetAccountRightsAsync(MarcEmailAddress));
      await AssertExceptionAsync<UnauthorizedStatusCode>("putAccountRights", async () => await client.PutAccountRightsAsync(MarcEmailAddress, new string[] { }));

      // Account Verification
      await AssertExceptionAsync<UnauthorizedStatusCode>("verifyAccount", async () => await client.GetAccountVerificationAsync(MarcEmailAddress));
    }

    /// <summary>
    /// Tests endpoints for the anonymous requests.  These requests allow anonymouse users
    /// 
    /// a.) Browse:
    ///     1. Releases
    ///     2. Card-sets
    ///     3. Card-sizes
    ///     4. Genres
    ///     5. Images
    ///     6. Manufacturers
    /// b.) Post Contact Us
    /// c.) Get Status
    /// d.) Login
    /// e.) Forgot password
    /// f.) Create an account
    /// 
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task AnonymousTests()
    {
      #region Arrange
      TradingCardsWikiAdministrativeClient client = await StartPublicServer();

      // Login the administrator.
      await LoginAdministratorAsync(client);

      // Create a setting.
      string settingName = (await client.PutSettingAsync("Test Setting", TestPutSetting)).Name;

      // Create a role.
      string roleName = (await client.PostRoleAsync(SamplePostRole)).Name;

      // Create a card-size.
      int cardSizeId = (await client.PostCardSizeAsync(PortraitPostCardSize)).Id;

      // Create a genre.
      int genreId = (await client.PostGenreAsync(StarWarsPostGenre)).Id;

      // Create a manufacturer.
      int manufacturerId = (await client.PostManufacturerAsync(ToppsPostManufacturer)).Id;

      // Create a release.
      int releaseId = (await client.PostReleaseAsync(SamplePostRelease)).Id;

      // Create a card-set.
      string cardSetGuid = await client.PostCardSetAsync(releaseId);

      // Add a couple images for a card.
      int frontImageId = (await client.PostImageAsync(cardSetGuid, SamplePngPostImage)).Id;
      int backImageId = (await client.PostImageAsync(cardSetGuid, SamplePngPostImage)).Id;

      // Save a card into the card-set.
      GetCardSetDetails getCardSetDetails = await client.PutCardSetAsync(cardSetGuid, SamplePutCardSet("Test Card-set", frontImageId, backImageId));

      // Now log the administrator out so that we can test anonymous requests.
      client.Logout();
      #endregion

      // Card Checklists Collection

      // Card-Sets Collection
      await AssertOkAsync("getCardSets", async () => await client.GetCardSetsAsync());

      // Card-Set
      await AssertOkAsync("getCardSet", async () => await client.GetCardSetAsync(cardSetGuid));

      // Card-Set Images Collection

      // Card-Set Checklists Collection

      // Card-Sizes Collection
      await AssertOkAsync("getCardSizes", async () => await client.GetCardSizesAsync());

      // Card-Size

      // Sessions Collection

      // Genres Collection
      await AssertOkAsync("getGenres", async () => await client.GetGenresAsync());

      // Genre

      // Image Bitmap
      await AssertOkAsync("getImage", async () => await client.GetImageAsync(frontImageId, "RawPoster"));

      // Image Details
      await AssertOkAsync("getImageDetails", async () => await client.GetImageDetailsAsync(frontImageId, "RawPoster"));

      // Image

      // Image Text

      // Oriented Image

      // Clockwise Rotated Image

      // Counter-clockwise Rotated Image

      // 180 Degree Rotated Image

      // Raw Image

      // Manufacturers Collection
      await AssertOkAsync("getManufacturers", async () => await client.GetManufacturersAsync());

      // Manufacturer

      // Monitors Collection

      // Releases Collection
      await AssertOkAsync("getReleases", async () => await client.GetReleasesAsync());

      // Release
      await AssertOkAsync("getRelease", async () => await client.GetReleaseAsync(releaseId));

      // Release Checklists Collection

      // Rights Collection

      // Roles Collection

      // Role

      // Settings Collection

      // Setting

      // Status
      await AssertOkAsync("getStatus", async () => await client.GetStatusAsync());

      // Alerts
      await AssertOkAsync("postAlert", async () => await client.PostAlertAsync(SamplePostAlert));

      // Accounts Collection
      await AssertOkAsync("postAccount", async () => await client.RegisterAccountAsync(MarcPostAccount));

      // Account

      // Account Outbox

      // Account Password
      MailMessage[] getAccountRecoveryTokenMailMessages = default!;
      await AssertOkAsync("getAccountRecoveryToken", async () =>
      {
        getAccountRecoveryTokenMailMessages = await InterceptMailMessages(async () =>
        {
          await client.GetAccountRecoveryTokenAsync(MarcEmailAddress);
        });
      });
      string resetToken = ExtractMailToken(getAccountRecoveryTokenMailMessages[0].Body);
      await AssertOkAsync("resetPassword", async () => await client.ResetPasswordAsync(MarcEmailAddress, new ResetPassword()
      {
        ResetPasswordToken = resetToken,
        NewPassword = MarcInitialPassword
      }));

      // Account Roles Collection

      // Account Rights Collection

      // Account Authenticiation
      await AssertOkAsync("login", async () => await client.LoginAsync(MarcEmailAddress, MarcInitialPassword));

      // Account Verification
    }

    /// <summary>
    /// Tests endpoints for the service unavailable, when site is in administrative mode.
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task ServiceUnavailableTests()
    {
      #region Arrange
      TradingCardsWikiAdministrativeClient client = await StartServer();

      // Login the administrator.
      await LoginAdministratorAsync(client);

      // Update the status to Open
      await client.PutStatusAsync(SiteStatusEnum.AdministrationOnly);

      // Create a setting.
      string settingName = (await client.PutSettingAsync("Test Setting", TestPutSetting)).Name;

      // Create a role.
      string roleName = (await client.PostRoleAsync(SamplePostRole)).Name;

      // Create a card-size.
      int cardSizeId = (await client.PostCardSizeAsync(PortraitPostCardSize)).Id;

      // Create a genre.
      int genreId = (await client.PostGenreAsync(StarWarsPostGenre)).Id;

      // Create a manufacturer.
      int manufacturerId = (await client.PostManufacturerAsync(ToppsPostManufacturer)).Id;

      // Create a release.
      int releaseId = (await client.PostReleaseAsync(SamplePostRelease)).Id;

      // Create a card-set.
      string cardSetGuid = await client.PostCardSetAsync(releaseId);

      // Add a couple images for a card.
      int frontImageId = (await client.PostImageAsync(cardSetGuid, SamplePngPostImage)).Id;
      int backImageId = (await client.PostImageAsync(cardSetGuid, SamplePngPostImage)).Id;

      // Save a card into the card-set.
      GetCardSetDetails getCardSetDetails = await client.PutCardSetAsync(cardSetGuid, SamplePutCardSet("Test Card-set", frontImageId, backImageId));

      // The administrator should be allowed to create an account.
      await AssertOkAsync("Create Account", async () => await client.RegisterAccountAsync(MarcPostAccount));

      // Logout the administrator.
      client.Logout();
      #endregion

      // Login as the user should fail.
      await AssertExceptionAsync<ServiceUnavailableStatusCode>("login", async () => await client.LoginAsync(MarcEmailAddress, MarcInitialPassword));
    }
  }
}
