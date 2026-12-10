namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Microsoft.AspNetCore.Mvc.Testing;

    using Xunit;

    // The administrator's own account, sent as a browser sends it: the password and the login
    // email changed in the panel. A test that changes the account runs on a site of its own, so
    // the shared one keeps the account every other test signs in with.
    public class AccountWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string NewPassword = "a new password for the tests";

        private const string NewEmail = "new-owner@example.com";

        private const string WrongPassword = "a wrong password for the tests";

        private readonly SqliteWebApplicationFactory server;

        public AccountWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task TheAccountPageSaysWhichEmailSignsIn()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            var page = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Account));

            Assert.Contains("You sign in as " + SqliteWebApplicationFactory.AdministratorEmail + ".", page);
            Assert.Contains("aria-current=\"page\">Account</a>", page);
        }

        // Without it the old password, which may be the one that leaked, would still open the
        // panel. And the administrator who changed it would be sent to the sign-in page.
        [Fact]
        public async Task AChangedPasswordReplacesTheOldOneAndKeepsThisBrowserInside()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient client = await site.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangePassword, PasswordFields(SqliteWebApplicationFactory.AdministratorPassword, NewPassword, NewPassword));

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.Account, answer.Headers.Location.OriginalString);

            HttpResponseMessage page = await client.GetAsync(AdminAddresses.Account);
            Assert.Equal(HttpStatusCode.OK, page.StatusCode);
            Assert.Contains(AccountRules.PasswordChangedMessage, await FormPages.PageOf(page));

            Assert.False(await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));
            Assert.True(await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, NewPassword));
        }

        // Without it whoever finds a browser left signed in could lock the owner out.
        [Fact]
        public async Task APasswordChangeWithAWrongCurrentPasswordIsRefused()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangePassword, PasswordFields(WrongPassword, NewPassword, NewPassword));
            var page = await FormPages.PageOf(answer);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            FormPages.AssertWrong(page, "Password_CurrentPassword", AccountRules.WrongCurrentPasswordMessage);
            Assert.DoesNotContain(AccountRules.PasswordChangedMessage, page);
        }

        [Fact]
        public async Task AnEmptyPasswordFormGetsAMessageUnderEachBox()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangePassword, PasswordFields(string.Empty, string.Empty, string.Empty));
            var page = await FormPages.PageOf(answer);

            FormPages.AssertWrong(page, "Password_CurrentPassword", AccountRules.PasswordRequiredMessage);
            FormPages.AssertWrong(page, "Password_NewPassword", AccountRules.NewPasswordRequiredMessage);
            FormPages.AssertWrong(page, "Password_ConfirmPassword", AccountRules.PasswordAgainRequiredMessage);
        }

        // The message names the number Identity counts by. A password written back into the
        // page would stand in its source, and in the browser's copy of it.
        [Fact]
        public async Task AShortPasswordAndTwoThatDifferGetTheirMessagesAndNoPasswordComesBack()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangePassword, PasswordFields(WrongPassword, "too short", "not the same"));
            var page = await FormPages.PageOf(answer);

            FormPages.AssertWrong(page, "Password_NewPassword", $"Use at least {GlobalConstants.PasswordMinimumLength} characters.");
            FormPages.AssertWrong(page, "Password_ConfirmPassword", AccountRules.PasswordsDifferMessage);
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Password_CurrentPassword"));
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Password_NewPassword"));
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Password_ConfirmPassword"));
        }

        // Without it the old address would go on signing in, and a forgotten password would be
        // sent to it.
        [Fact]
        public async Task AChangedEmailIsTheOnlyOneThatSignsIn()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient client = await site.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangeEmail, EmailFields(NewEmail, SqliteWebApplicationFactory.AdministratorPassword));

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.Account, answer.Headers.Location.OriginalString);

            var page = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Account));
            Assert.Contains(AccountRules.EmailChangedMessage(NewEmail), page);
            Assert.Contains("You sign in as " + NewEmail + ".", page);

            Assert.False(await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));
            Assert.True(await SignsInAsync(site, NewEmail, SqliteWebApplicationFactory.AdministratorPassword));
        }

        [Fact]
        public async Task AnEmailChangeWithAWrongPasswordIsRefusedAndKeepsTheAddressTyped()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangeEmail, EmailFields(NewEmail, WrongPassword));
            var page = await FormPages.PageOf(answer);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            FormPages.AssertWrong(page, "Email_CurrentPassword", AccountRules.WrongCurrentPasswordMessage);
            Assert.Contains("value=\"" + NewEmail + "\"", FormPages.FieldOf(page, "Email_NewEmail"));
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Email_CurrentPassword"));
            Assert.Contains("You sign in as " + SqliteWebApplicationFactory.AdministratorEmail + ".", page);
        }

        [Fact]
        public async Task AnEmailThatIsNotAnAddressGetsItsMessage()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Account, AdminAddresses.ChangeEmail, EmailFields("owner@example", string.Empty));
            var page = await FormPages.PageOf(answer);

            FormPages.AssertWrong(page, "Email_NewEmail", AccountRules.EmailShapeMessage);
            FormPages.AssertWrong(page, "Email_CurrentPassword", AccountRules.PasswordRequiredMessage);
            Assert.Contains("value=\"owner@example\"", FormPages.FieldOf(page, "Email_NewEmail"));
        }

        private static Dictionary<string, string> PasswordFields(string current, string newPassword, string again)
        {
            return new Dictionary<string, string>
            {
                ["Password.CurrentPassword"] = current,
                ["Password.NewPassword"] = newPassword,
                ["Password.ConfirmPassword"] = again,
            };
        }

        private static Dictionary<string, string> EmailFields(string newEmail, string currentPassword)
        {
            return new Dictionary<string, string>
            {
                ["Email.NewEmail"] = newEmail,
                ["Email.CurrentPassword"] = currentPassword,
            };
        }

        // Whether the sign-in form, sent from a browser of its own, opens the panel.
        private static async Task<bool> SignsInAsync(SqliteWebApplicationFactory site, string email, string password)
        {
            HttpClient client = site.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.SignIn, new Dictionary<string, string>
            {
                ["Form.Email"] = email,
                ["Form.Password"] = password,
            });

            return answer.StatusCode == HttpStatusCode.Redirect;
        }
    }
}
