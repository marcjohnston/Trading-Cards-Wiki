using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.www.Rights
{
  /// <summary>
  /// Represents all of the application rights.
  /// </summary>
  public static class RightsModule
  {
    /// <summary>
    /// Returns a list of all of the application rights.
    /// </summary>
    /// <returns></returns>
    public static GetRight[] GetAllRights()
    {
      return new GetRight[]
      {
        new GetRight() { Name = "PutStatus", Description = "Can update the site-status."},

        new GetRight() { Name = "UIAdminApi", Description = "Can view administrative API documentation."},

        new GetRight() { Name = "PutChecklist", Description = "[HttpPut] /cards/{guid}/checklists"},

        new GetRight() { Name = "PostCardSize", Description = "[HttpPost] /card-sizes"},
        new GetRight() { Name = "PutCardSize", Description = "[HttpPut] /card-sizes/{id}"},
        new GetRight() { Name = "DeleteCardSize", Description = "[HttpDelete] /card-sizes/{id}"},

        new GetRight() { Name = "PostCardSet", Description = "[HttpPost] /card-sets"},
        new GetRight() { Name = "PutCardSet", Description = "[HttpPut] /card-sets/{id}"},
        new GetRight() { Name = "DeleteCardSet", Description = "[HttpDelete] /card-sets/{id}"},
        new GetRight() { Name = "PostCardSetImage", Description = "[HttpPost] /card-sets/{id}/images"},

        new GetRight() { Name = "PostGenre", Description = "[HttpPost] /genres"},
        new GetRight() { Name = "PutGenre", Description = "[HttpPut] /genres/{id}"},
        new GetRight() { Name = "DeleteGenre", Description = "[HttpDelete] /genres/{id}"},

        new GetRight() { Name = "DeskewImage", Description = "[HttpPatch] /images/{id}/deskew"},
        new GetRight() { Name = "RestoreImage", Description = "[HttpPatch] /images/{id}/restore"},
        new GetRight() { Name = "RotateImageClockwise", Description = "[HttpPatch] /images/{id}/rotate-cw"},
        new GetRight() { Name = "RotateImageCounterClockwise", Description = "[HttpPatch] /images/{id}/rotate-ccw"},
        new GetRight() { Name = "RotateImage180", Description = "[HttpPatch] /images/{id}/rotate-180"},
        new GetRight() { Name = "AutoOrientImage", Description = "[HttpPatch] /images/{id}/auto-orient"},
        new GetRight() { Name = "RecognizeImageText", Description = "[HttpPatch] /images/{id}/recognize-text"},
        new GetRight() { Name = "PutImage", Description = "[HttpPut] /images/{id}"},

        new GetRight() { Name = "PostManufacturer", Description = "[HttpPost] /manufacturers"},
        new GetRight() { Name = "PutManufacturer", Description = "[HttpPut] /manufacturers/{id}"},
        new GetRight() { Name = "DeleteManufacturer", Description = "[HttpDelete] /manufacturers/{id}"},

        new GetRight() { Name = "PutRelease", Description = "[HttpPut] /releases/{id}"},
        new GetRight() { Name = "DeleteRelease", Description = "[HttpDelete] /releases/{id}"},
        new GetRight() { Name = "PostRelease", Description = "[HttpPost] /releases"},

        new GetRight() { Name = "GetAccounts", Description = "[HttpGet] /accounts"},
        new GetRight() { Name = "DeleteAccount", Description = "[HttpDelete] /accounts/{email-address}"},

        new GetRight() { Name = "GetAccountRoles", Description = "[HttpGet] /accounts/{email-address}/roles"},
        new GetRight() { Name = "PostAccountRoles", Description = "[HttpPost] /accounts/{email-address}/roles"},
        new GetRight() { Name = "PutAccountRoles", Description = "[HttpPut] /accounts/{email-address}/roles"},
        new GetRight() { Name = "DeleteAccountRoles", Description = "[HttpDelete] /accounts/{email-address}/roles"},

        new GetRight() { Name = "GetAccountRights", Description = "[HttpGet] /accounts/{email-address}/rights"},
        new GetRight() { Name = "PostAccountRights", Description = "[HttpPost] /accounts/{email-address}/rights"},
        new GetRight() { Name = "PutAccountRights", Description = "[HttpPut] /accounts/{email-address}/rights"},
        new GetRight() { Name = "DeleteAccountRights", Description = "[HttpDelete] /accounts/{email-address}/rights"},

        new GetRight() { Name = "PostAccountEmail", Description = "[HttpPost] /accounts/{email-address}/outbox\nSends email to the email-address specified by {email-address}."},

        new GetRight() { Name = "PostAccountAuthentication", Description = "[HttpPost] /accounts/{email-address}/authentication\nAuthenticates the account specified by {email-address}."},

        new GetRight() { Name = "GetAccountPassword", Description = "[HttpGet] /accounts/{email-address}/password\nSends a reset password email to the email address specified by {email-address}."},
        new GetRight() { Name = "PostAccountVerification", Description = "[HttpPost] /accounts/{email-address}/password\nResets the password for the email address specified by {email-address}."},
        new GetRight() { Name = "PutAccountVerification", Description = "[HttpPut] /accounts/{email-address}/password\nChanges the password for the email address specified by {email-address}."},

        new GetRight() { Name = "GetMonitors", Description = "[HttpGet] /monitors"},

        new GetRight() { Name = "GetSessions", Description = "[HttpGet] /sessions"},

        new GetRight() { Name = "GetRoles", Description = "[HttpGet] /roles"},
        new GetRight() { Name = "PostRole", Description = "[HttpPost] /roles"},
        new GetRight() { Name = "PutRole", Description = "[HttpPut] /roles/{role-name}"},
        new GetRight() { Name = "DeleteRole", Description = "[HttpDelete] /roles/{role-name}\nDeletes the role specified by {role-name}."},

        new GetRight() { Name = "GetSettings", Description = "[HttpGet] /settings"},
        new GetRight() { Name = "GetSetting", Description = "[HttpGet] /settings/{name}"},
        new GetRight() { Name = "PutSetting", Description = "[HttpPut] /settings/{name}"},

        new GetRight() { Name = "GetRights", Description = "[HttpGet] /rights"}
      };
    }
  }
}
