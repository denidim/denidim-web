namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Web.Services.Forms;

    using Microsoft.AspNetCore.Mvc.Testing;

    using Xunit;

    // The administrator's own account, sent as a browser sends it: the password and the login
    // email changed in the panel, and a forgotten password reset through the emailed link. A
    // test that changes the account, or counts the emails, runs on a site of its own, so the
    // shared one keeps the account every other test signs in with.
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

        // The page says the same for the login and for a stranger's address, so it tells a
        // stranger nothing. Only the login is sent a link, and to the address the account holds:
        // nothing typed into the form reaches the email.
        [Fact]
        public async Task AForgottenPasswordIsAnsweredTheSameAndOnlyTheLoginGetsALink()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient client = ClientOf(site);

            HttpResponseMessage stranger = await FormPages.PostAsync(client, AdminAddresses.ForgotPassword, ForgotFields("nobody@example.com"));
            Assert.Equal(HttpStatusCode.Redirect, stranger.StatusCode);
            Assert.Equal(AdminAddresses.ForgotPassword, stranger.Headers.Location.OriginalString);
            var strangersPage = await FormPages.PageOf(await client.GetAsync(AdminAddresses.ForgotPassword));
            Assert.Empty(site.Emails.Sent);

            HttpResponseMessage login = await FormPages.PostAsync(client, AdminAddresses.ForgotPassword, ForgotFields("OWNER@EXAMPLE.COM"));
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            var loginsPage = await FormPages.PageOf(await client.GetAsync(AdminAddresses.ForgotPassword));

            Assert.Contains("If that address is the one this site signs in with, an email with a link is on its way.", strangersPage);
            Assert.Equal(strangersPage, loginsPage);

            FakeEmailSender.SentEmail email = Assert.Single(site.Emails.Sent);
            Assert.Equal(SqliteWebApplicationFactory.AdministratorEmail, email.To);
            Assert.DoesNotContain("OWNER@EXAMPLE.COM", email.HtmlContent);
        }

        // A program fills in the box no person sees. It is answered as a person is, and no email
        // goes.
        [Fact]
        public async Task AProgramsRequestIsAnsweredTheSameAndSendsNothing()
        {
            using var site = new SqliteWebApplicationFactory();
            Dictionary<string, string> fields = ForgotFields(SqliteWebApplicationFactory.AdministratorEmail);
            fields[FormGuard.HoneypotFieldName] = "filled in";

            HttpResponseMessage answer = await FormPages.PostAsync(ClientOf(site), AdminAddresses.ForgotPassword, fields);

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Empty(site.Emails.Sent);
        }

        [Fact]
        public async Task AnEmptyForgottenPasswordFormGetsItsMessage()
        {
            HttpResponseMessage answer = await FormPages.PostAsync(ClientOf(this.server), AdminAddresses.ForgotPassword, ForgotFields(string.Empty));

            FormPages.AssertWrong(await FormPages.PageOf(answer), "Form_Email", AccountRules.EmailRequiredMessage);
        }

        [Fact]
        public async Task TheSignInPageLinksToTheForgottenPassword()
        {
            var page = await ClientOf(this.server).GetStringAsync(AdminAddresses.SignIn);

            Assert.Contains("href=\"" + AdminAddresses.ForgotPassword + "\"", page);
        }

        // The link sets a new password, and opens a login that wrong passwords paused: a
        // forgotten password is the usual reason for them. A link works once.
        [Fact]
        public async Task TheLinkSetsANewPasswordLiftsAPauseAndWorksOnce()
        {
            using var site = new SqliteWebApplicationFactory();
            for (var i = 0; i < AccountRules.WrongPasswordsBeforePause; i++)
            {
                await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, WrongPassword);
            }

            string link = await AskForALinkAsync(site);
            HttpClient client = ClientOf(site);
            Assert.Contains("<h1>Choose a new password</h1>", await FormPages.PageOf(await client.GetAsync(link)));

            HttpResponseMessage answer = await FormPages.PostAsync(client, link, AdminAddresses.ResetPassword, ResetFields(NewPassword, NewPassword));

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.SignIn, answer.Headers.Location.OriginalString);
            Assert.Contains(AccountRules.PasswordResetMessage, await FormPages.PageOf(await client.GetAsync(AdminAddresses.SignIn)));

            Assert.True(await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, NewPassword));
            Assert.False(await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));

            Assert.Contains("<h1>This link no longer works.</h1>", await FormPages.PageOf(await client.GetAsync(link)));
        }

        // A mail program can cut a long link short. Cut by one letter, it says so when it is
        // opened, and a form sent with it sets nothing.
        [Fact]
        public async Task ALinkWithALetterCutOffNoLongerWorks()
        {
            using var site = new SqliteWebApplicationFactory();
            string link = await AskForALinkAsync(site);
            string cut = link.Substring(0, link.Length - 1);
            HttpClient client = ClientOf(site);

            var opened = await FormPages.PageOf(await client.GetAsync(cut));
            Assert.Contains("<h1>This link no longer works.</h1>", opened);
            Assert.Contains("href=\"" + AdminAddresses.ForgotPassword + "\"", opened);
            Assert.DoesNotContain("Form.NewPassword", opened);

            Dictionary<string, string> fields = ResetFields(NewPassword, NewPassword);
            fields["Form.Code"] = cut.Substring(cut.IndexOf("code=", StringComparison.Ordinal) + "code=".Length);
            HttpResponseMessage sent = await FormPages.PostAsync(client, link, AdminAddresses.ResetPassword, fields);

            Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
            Assert.Contains("<h1>This link no longer works.</h1>", await FormPages.PageOf(sent));
            Assert.True(await SignsInAsync(site, SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));
        }

        [Fact]
        public async Task TheResetPageOpenedWithoutALinkIsNotFound()
        {
            HttpResponseMessage answer = await ClientOf(this.server).GetAsync(AdminAddresses.ResetPassword);

            Assert.Equal(HttpStatusCode.NotFound, answer.StatusCode);
        }

        // The link stays in the form, so the person can try again, and no password comes back.
        [Fact]
        public async Task AWrongResetFormComesBackWithItsMessagesAndNoPassword()
        {
            string link = await AskForALinkAsync(this.server);

            HttpResponseMessage answer = await FormPages.PostAsync(ClientOf(this.server), link, AdminAddresses.ResetPassword, ResetFields("too short", "not the same"));
            var page = await FormPages.PageOf(answer);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            FormPages.AssertWrong(page, "Form_NewPassword", $"Use at least {GlobalConstants.PasswordMinimumLength} characters.");
            FormPages.AssertWrong(page, "Form_ConfirmPassword", AccountRules.PasswordsDifferMessage);
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Form_NewPassword"));
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Form_ConfirmPassword"));
            Assert.Contains("name=\"Form.Code\"", page);
        }

        private static Dictionary<string, string> ForgotFields(string email)
        {
            return new Dictionary<string, string>
            {
                ["Form.Email"] = email,
            };
        }

        private static Dictionary<string, string> ResetFields(string newPassword, string again)
        {
            return new Dictionary<string, string>
            {
                ["Form.NewPassword"] = newPassword,
                ["Form.ConfirmPassword"] = again,
            };
        }

        // Asks for a link for the tests' administrator, and gives the address it leads to on the
        // site, read from the last email as a mail program reads it.
        private static async Task<string> AskForALinkAsync(SqliteWebApplicationFactory site)
        {
            await FormPages.PostAsync(ClientOf(site), AdminAddresses.ForgotPassword, ForgotFields(SqliteWebApplicationFactory.AdministratorEmail));

            var html = site.Emails.Sent.Last().HtmlContent;
            var href = Regex.Match(html, "href=\"([^\"]+)\"").Groups[1].Value;
            return new Uri(WebUtility.HtmlDecode(href)).PathAndQuery;
        }

        private static HttpClient ClientOf(SqliteWebApplicationFactory site)
        {
            return site.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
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
            HttpResponseMessage answer = await FormPages.PostAsync(ClientOf(site), AdminAddresses.SignIn, new Dictionary<string, string>
            {
                ["Form.Email"] = email,
                ["Form.Password"] = password,
            });

            return answer.StatusCode == HttpStatusCode.Redirect;
        }
    }
}
