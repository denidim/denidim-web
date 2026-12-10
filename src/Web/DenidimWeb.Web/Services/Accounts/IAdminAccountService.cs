namespace DenidimWeb.Web.Services.Accounts
{
    using System;
    using System.Security.Claims;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Identity;

    // Signing the administrator in and out of the admin panel, their own account (the password
    // and the email they sign in with), and a forgotten password.
    public interface IAdminAccountService
    {
        // Yes when the email and the password are right and the login is not paused. A wrong
        // password counts towards the pause.
        Task<bool> SignInAsync(string email, string password, bool keepSignedIn);

        Task SignOutAsync();

        // The email the signed-in administrator signs in with.
        Task<string> GetLoginEmailAsync(ClaimsPrincipal admin);

        // Asks for the current password. The browser that changed it stays signed in.
        Task<IdentityResult> ChangePasswordAsync(ClaimsPrincipal admin, string currentPassword, string newPassword);

        // Asks for the current password, which is the proof that the owner of the account is
        // asking, so no email goes to the new address to confirm it.
        Task<IdentityResult> ChangeLoginEmailAsync(ClaimsPrincipal admin, string newEmail, string currentPassword);

        // Emails a link for a new password when the address is the administrator's login, and
        // does nothing otherwise. The caller learns nothing either way, so the page cannot tell
        // a stranger which address signs in. linkFor makes the link from the account's id and
        // the one-time code.
        Task SendPasswordResetLinkAsync(string email, Func<string, string, string> linkFor);

        // Whether a link still works: not too old, not used, not cut short.
        Task<bool> IsResetLinkValidAsync(string userId, string code);

        // Sets the new password when the link still works, and ends a pause.
        Task<IdentityResult> ResetPasswordAsync(string userId, string code, string newPassword);
    }
}
