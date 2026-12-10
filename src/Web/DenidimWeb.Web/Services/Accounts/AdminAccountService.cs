namespace DenidimWeb.Web.Services.Accounts
{
    using System.Security.Claims;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Logging;

    public class AdminAccountService : IAdminAccountService
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ILogger<AdminAccountService> logger;

        public AdminAccountService(SignInManager<ApplicationUser> signInManager, ILogger<AdminAccountService> logger)
        {
            this.signInManager = signInManager;
            this.logger = logger;
        }

        public async Task<bool> SignInAsync(string email, string password, bool keepSignedIn)
        {
            // Found by the email, which is what the form asks for, so a sign-in keeps working
            // whatever the account's user name is.
            ApplicationUser user = await this.signInManager.UserManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            // A wrong password counts towards the pause only when Identity is asked to count it.
            SignInResult result = await this.signInManager.PasswordSignInAsync(user, password, keepSignedIn, lockoutOnFailure: true);

            // No address in the line: the log says what happened, not who to.
            if (result.IsLockedOut)
            {
                this.logger.LogWarning("A sign-in was refused: the login is paused after too many wrong passwords.");
            }

            return result.Succeeded;
        }

        public Task SignOutAsync()
        {
            return this.signInManager.SignOutAsync();
        }

        public async Task<string> GetLoginEmailAsync(ClaimsPrincipal admin)
        {
            ApplicationUser user = await this.signInManager.UserManager.GetUserAsync(admin);
            return user?.Email;
        }

        public async Task<IdentityResult> ChangePasswordAsync(ClaimsPrincipal admin, string currentPassword, string newPassword)
        {
            UserManager<ApplicationUser> users = this.signInManager.UserManager;
            ApplicationUser user = await users.GetUserAsync(admin);
            if (user == null)
            {
                return IdentityResult.Failed(users.ErrorDescriber.DefaultError());
            }

            IdentityResult result = await users.ChangePasswordAsync(user, currentPassword, newPassword);
            if (result.Succeeded)
            {
                // A new password ends every sign-in made with the old one, this one included.
                // Signing this browser in again keeps the administrator where they are. Any other
                // browser is signed out the next time Identity checks, within half an hour.
                await this.signInManager.RefreshSignInAsync(user);
                this.logger.LogInformation("The administrator's password was changed in the admin panel.");
            }

            return result;
        }

        public async Task<IdentityResult> ChangeLoginEmailAsync(ClaimsPrincipal admin, string newEmail, string currentPassword)
        {
            UserManager<ApplicationUser> users = this.signInManager.UserManager;
            ApplicationUser user = await users.GetUserAsync(admin);
            if (user == null)
            {
                return IdentityResult.Failed(users.ErrorDescriber.DefaultError());
            }

            if (!await users.CheckPasswordAsync(user, currentPassword))
            {
                return IdentityResult.Failed(users.ErrorDescriber.PasswordMismatch());
            }

            // The user name is kept the same as the email, as FirstAdministrator made it. One
            // save, which also ends every other sign-in to the account. Identity refuses a name
            // another account holds, and then nothing is saved.
            user.UserName = newEmail;
            user.Email = newEmail;
            user.EmailConfirmed = true;

            IdentityResult result = await users.UpdateSecurityStampAsync(user);
            if (result.Succeeded)
            {
                await this.signInManager.RefreshSignInAsync(user);
                this.logger.LogInformation("The administrator's login email was changed in the admin panel.");
            }

            return result;
        }
    }
}
