namespace DenidimWeb.Services.Data.Emails
{
    using System.Threading.Tasks;

    // The emails about the administrator's own account. Who may be sent one is decided by
    // AdminAccountService. Each answers whether the email went, and none throws.
    public interface IAccountEmails
    {
        // The link for choosing a new password, to the address the site signs in with.
        Task<bool> PasswordResetLinkAsync(string to, string link);
    }
}
