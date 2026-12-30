using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Api;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.MailServices;

namespace TradingCardsWiki.Tests.IntegrationTests
{
  [TestClass]
  public class AccountCreationProcessTests : BaseTests
  {
    /// <summary>
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task Succeeds()
    {
      #region Arrange
      TradingCardsWikiAdministrativeClient client = await StartPublicServer();
      #endregion

      // Create an account
      await AssertOkAsync("Create Account", async () => await client.RegisterAccountAsync(MarcPostAccount));

      // Attempt to get a verification email for that account should fail because we are not logged in.
      await AssertExceptionAsync<UnauthorizedStatusCode>("Verify Account as Anonymous", async () => await client.GetAccountVerificationAsync(MarcEmailAddress));

      // Attempt to change the password for that account should fail because we are not logged in.
      await AssertExceptionAsync<UnauthorizedStatusCode>("changePassword", async () => await client.ChangePasswordAsync(MarcEmailAddress, new ChangePassword()
      {
        CurrentPassword = MarcInitialPassword,
        NewPassword = MarcNewPassword
      }));

      // Login to the account
      await AssertOkAsync("login", async () => await client.LoginAsync(MarcEmailAddress, MarcInitialPassword));

      // Attempt to get a verification email for a different account.
      await AssertExceptionAsync<ForbiddenStatusCode>("Verify Account as Other Account", async () => await client.GetAccountVerificationAsync(AdministratorEmailAddress));

      // Attempt to change to password for a different account should fail.
      await AssertExceptionAsync<ForbiddenStatusCode>("changePassword", async () => await client.ChangePasswordAsync(AdministratorEmailAddress, new ChangePassword()
      {
        CurrentPassword = AdministratorPassword,
        NewPassword = AdministratorPassword
      }));

      // Change the password
      await AssertOkAsync("changePassword", async () => await client.ChangePasswordAsync(MarcEmailAddress, new ChangePassword()
      {
        CurrentPassword = MarcInitialPassword,
        NewPassword = MarcNewPassword
      }));

      // Logout
      client.Logout();

      // Login using the original password should fail because we just changed it.
      await AssertExceptionAsync<NotFoundStatusCode>("login", async () => await client.LoginAsync(MarcEmailAddress, MarcInitialPassword));

      // Request a recovery token.
      MailMessage[] getAccountRecoveryTokenMailMessages = default!;
      await AssertOkAsync("getAccountRecoveryToken", async () =>
      {
        getAccountRecoveryTokenMailMessages = await InterceptMailMessages(async () =>
        {
          await client.GetAccountRecoveryTokenAsync(MarcEmailAddress);
        });
      });
      string resetToken = ExtractMailToken(getAccountRecoveryTokenMailMessages[0].Body);

      // Reset the password using an invalid recovery token should fail.
      string newResetPassword = $"{MarcNewPassword}{MarcNewPassword}";
      await AssertExceptionAsync<ForbiddenStatusCode>("resetPassword", async () => await client.ResetPasswordAsync(MarcEmailAddress, new ResetPassword()
      {
        ResetPasswordToken = $"{resetToken}{resetToken}",
        NewPassword = newResetPassword
      }));

      // Reset the password using an empty recovery token should fail.
      await AssertExceptionAsync<ForbiddenStatusCode>("resetPassword", async () => await client.ResetPasswordAsync(MarcEmailAddress, new ResetPassword()
      {
        ResetPasswordToken = "",
        NewPassword = newResetPassword
      }));

      // Reset the password using that recovery token.
      await AssertOkAsync("resetPassword", async () => await client.ResetPasswordAsync(MarcEmailAddress, new ResetPassword()
      {
        ResetPasswordToken = resetToken,
        NewPassword = newResetPassword
      }));

      // Login using the old password should fail.
      await AssertExceptionAsync<NotFoundStatusCode>("login", async () => await client.LoginAsync(MarcEmailAddress, MarcNewPassword));

      // Login using the new password.
      await AssertOkAsync("login", async () => await client.LoginAsync(MarcEmailAddress, newResetPassword));

      // Request a verification email
      MailMessage[] verifyAccountMailMessages = default!;
      await AssertOkAsync("verifyAccount", async () =>
      {
        verifyAccountMailMessages = await InterceptMailMessages(async () =>
        {
          await client.GetAccountVerificationAsync(MarcEmailAddress);
        });
      });

      // Verify the account.
      string verifyToken = ExtractMailToken(verifyAccountMailMessages[0].Body);
      await AssertOkAsync("verifyAccount", async () => await client.VerifyAccountAsync(MarcEmailAddress, new VerifyAccount()
      {
        VerificationToken = verifyToken
      }));

      // Logout
      client.Logout();

      // Login as administrator
      await LoginAdministratorAsync(client);

      // Delete the account.
      await AssertOkAsync("deleteAccount", async () => await client.DeleteAccountAsync(MarcEmailAddress));

      // Logout
      client.Logout();

      // Attempt to login to deleted account should fail.
      await AssertExceptionAsync<NotFoundStatusCode>("login", async () => await client.LoginAsync(MarcEmailAddress, newResetPassword));
    }
  }
}
