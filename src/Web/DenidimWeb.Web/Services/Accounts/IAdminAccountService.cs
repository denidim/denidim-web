namespace DenidimWeb.Web.Services.Accounts
{
    using System.Threading.Tasks;

    // Signing the administrator in and out of the admin panel.
    public interface IAdminAccountService
    {
        // Yes when the email and the password are right and the login is not paused. A wrong
        // password counts towards the pause.
        Task<bool> SignInAsync(string email, string password, bool keepSignedIn);

        Task SignOutAsync();
    }
}
