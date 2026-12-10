namespace DenidimWeb.Web.Services.Accounts
{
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
    }
}
