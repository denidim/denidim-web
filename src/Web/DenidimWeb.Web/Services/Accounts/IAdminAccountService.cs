namespace DenidimWeb.Web.Services.Accounts
{
    using System.Security.Claims;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Identity;

    // Signing the administrator in and out of the admin panel, and their own account: the
    // password and the email they sign in with.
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
    }
}
