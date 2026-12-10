namespace DenidimWeb.Services.Data.Emails
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Messaging;

    using Microsoft.Extensions.Logging;

    using static DenidimWeb.Services.Data.Emails.EmailLayout;

    // Every word of the emails about the administrator's own account, put together from
    // EmailLayout's parts.
    public class AccountEmails : IAccountEmails
    {
        private readonly IEmailSender emailSender;
        private readonly ILogger<AccountEmails> logger;

        public AccountEmails(IEmailSender emailSender, ILogger<AccountEmails> logger)
        {
            this.emailSender = emailSender;
            this.logger = logger;
        }

        // The link is the site's own, not typed by anyone, and is still encoded: its address
        // holds an "&", which HTML writes as "&amp;".
        public async Task<bool> PasswordResetLinkAsync(string to, string link)
        {
            var site = new Uri(GlobalConstants.SiteUrl).Host;
            var address = EmailText.Encode(link);

            var body = Paragraph("Hello,")
                + Paragraph($"Someone asked for a new password for the admin panel of {site}. If that was you, choose one here:")
                + Paragraph(Link(address, address))
                + Paragraph($"The link works for {AccountRules.ResetLinkHours} hours and only once.")
                + Paragraph("If you didn't ask for this, ignore this email. Your password stays as it is.");

            try
            {
                await this.emailSender.SendEmailAsync(GlobalConstants.ContactEmail, WebsiteFromName, to, "Choose a new password", Document(body));
                return true;
            }
            catch (Exception ex)
            {
                // Neither the address nor the failure itself is logged: an email service's
                // answer can quote the address it refused. The type of the failure says whether
                // the service refused the email or could not be reached.
                this.logger.LogError("Email not sent: the password reset link ({FailureType})", ex.GetType().Name);
                return false;
            }
        }
    }
}
