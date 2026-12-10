namespace DenidimWeb.Services.Data.Tests
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Emails;

    using Microsoft.Extensions.Logging;

    using Xunit;

    // The email with the link for choosing a new password.
    public class AccountEmailsTests
    {
        private const string To = "owner@example.com";

        private const string Link = "https://localhost/administration/reset-password?userId=1&code=abc";

        private readonly FakeEmailSender sender = new FakeEmailSender();
        private readonly RecordingLogger<AccountEmails> log = new RecordingLogger<AccountEmails>();

        [Fact]
        public async Task TheLinkGoesToTheAddressItWasAskedForFromTheWebsite()
        {
            Assert.True(await this.Emails().PasswordResetLinkAsync(To, Link));

            FakeEmailSender.SentEmail email = Assert.Single(this.sender.Sent);
            Assert.Equal(GlobalConstants.ContactEmail, email.From);
            Assert.Equal("Denidim Web Services website", email.FromName);
            Assert.Equal(To, email.To);
            Assert.Null(email.ReplyTo);
            Assert.Equal("Choose a new password", email.Subject);
        }

        // The "&" of the address is written as HTML writes it, so a mail program reads the
        // whole link and not the part before it.
        [Fact]
        public async Task TheEmailCarriesTheLinkAndHowLongItWorks()
        {
            await this.Emails().PasswordResetLinkAsync(To, Link);

            var html = Assert.Single(this.sender.Sent).HtmlContent;
            var encoded = "https://localhost/administration/reset-password?userId=1&amp;code=abc";
            Assert.Contains($"<a href=\"{encoded}\">{encoded}</a>", html);
            Assert.Contains("for the admin panel of denidimweb.co.uk.", html);
            Assert.Contains($"The link works for {AccountRules.ResetLinkHours} hours and only once.", html);
            Assert.Contains("If you didn't ask for this, ignore this email. Your password stays as it is.", html);
        }

        // The page that asked for the link says the same whether it went or not, so a failure
        // must not throw, and the log must not hold the address.
        [Fact]
        public async Task AnEmailThatDoesNotGoSaysSoAndLogsNoAddress()
        {
            this.sender.Refuses = to => true;

            Assert.False(await this.Emails().PasswordResetLinkAsync(To, Link));

            RecordingLogger<AccountEmails>.Entry entry = Assert.Single(this.log.Entries);
            Assert.Equal(LogLevel.Error, entry.Level);
            Assert.Contains("password reset link", entry.Message);
            Assert.Contains("InvalidOperationException", entry.Message);
            Assert.DoesNotContain(To, entry.Message);
            Assert.Null(entry.Exception);
        }

        private AccountEmails Emails()
        {
            return new AccountEmails(this.sender, this.log);
        }
    }
}
