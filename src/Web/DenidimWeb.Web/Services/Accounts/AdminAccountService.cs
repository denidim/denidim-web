namespace DenidimWeb.Web.Services.Accounts
{
    using System;
    using System.Security.Claims;
    using System.Text;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Emails;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.WebUtilities;
    using Microsoft.Extensions.Logging;

    public class AdminAccountService : IAdminAccountService
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IAccountEmails accountEmails;
        private readonly ILogger<AdminAccountService> logger;

        public AdminAccountService(
            SignInManager<ApplicationUser> signInManager,
            IAccountEmails accountEmails,
            ILogger<AdminAccountService> logger)
        {
            this.signInManager = signInManager;
            this.accountEmails = accountEmails;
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

        public async Task SendPasswordResetLinkAsync(string email, Func<string, string, string> linkFor)
        {
            UserManager<ApplicationUser> users = this.signInManager.UserManager;
            ApplicationUser user = await users.FindByEmailAsync(email);
            if (user == null || !await users.IsInRoleAsync(user, GlobalConstants.AdministratorRoleName))
            {
                // No address in the line: the log says it happened, not who was asked about.
                this.logger.LogInformation("A new password was asked for an address that is not the administrator's login. Nothing was sent.");
                return;
            }

            // The code is made of signs a link cannot carry as they are ("+", "/", "="), so it
            // travels in the link in a form that can, and is turned back on the way in.
            var code = await users.GeneratePasswordResetTokenAsync(user);
            var link = linkFor(user.Id, WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code)));

            // To the address the account holds, not the one typed: the two may differ in their
            // capitals, and nothing typed into a public form goes into an email.
            await this.accountEmails.PasswordResetLinkAsync(user.Email, link);
        }

        public async Task<bool> IsResetLinkValidAsync(string userId, string code)
        {
            UserManager<ApplicationUser> users = this.signInManager.UserManager;
            (ApplicationUser user, string token) = await this.FromLinkAsync(userId, code);

            return user != null
                && await users.VerifyUserTokenAsync(user, users.Options.Tokens.PasswordResetTokenProvider, UserManager<ApplicationUser>.ResetPasswordTokenPurpose, token);
        }

        public async Task<IdentityResult> ResetPasswordAsync(string userId, string code, string newPassword)
        {
            UserManager<ApplicationUser> users = this.signInManager.UserManager;
            (ApplicationUser user, string token) = await this.FromLinkAsync(userId, code);
            if (user == null)
            {
                return IdentityResult.Failed(users.ErrorDescriber.InvalidToken());
            }

            IdentityResult result = await users.ResetPasswordAsync(user, token, newPassword);
            if (result.Succeeded)
            {
                // The link proved who is asking, so a login paused by wrong passwords opens
                // again: a forgotten password is the usual reason for them, and the way out of the
                // pause must not be a second wait.
                await users.SetLockoutEndDateAsync(user, null);
                await users.ResetAccessFailedCountAsync(user);
                this.logger.LogInformation("The administrator's password was reset through an emailed link.");
            }

            return result;
        }

        // The account and the code a link carries. No account when the link names none of ours,
        // or when its code cannot be turned back: cut short in a mail program, or made up.
        private async Task<(ApplicationUser User, string Token)> FromLinkAsync(string userId, string code)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
            {
                return (null, null);
            }

            string token;
            try
            {
                token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return (null, null);
            }

            return (await this.signInManager.UserManager.FindByIdAsync(userId), token);
        }
    }
}
