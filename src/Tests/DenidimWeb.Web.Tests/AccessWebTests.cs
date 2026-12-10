namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Microsoft.AspNetCore.Mvc.Testing;

    using Xunit;

    // The door of the admin panel: the sign-in form and signing out, sent as a browser sends
    // them.
    public class AccessWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string EmailField = "Form.Email";

        private const string PasswordField = "Form.Password";

        private const string WrongPassword = "a wrong password for the tests";

        private readonly SqliteWebApplicationFactory server;

        public AccessWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task TheRightPasswordLandsOnTheDashboard()
        {
            HttpClient client = this.Client();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.SignIn, Fields(SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.Start, answer.Headers.Location.OriginalString);

            HttpResponseMessage dashboard = await client.GetAsync(AdminAddresses.Start);
            var page = await FormPages.PageOf(dashboard);
            Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
            Assert.Contains("<h1>Dashboard</h1>", page);
            Assert.Contains("aria-current=\"page\">Dashboard</a>", page);
            Assert.Contains("action=\"" + AdminAddresses.SignOut + "\"", page);
        }

        // One sentence for every failure tells a stranger nothing about which address is the
        // login.
        [Theory]
        [InlineData(SqliteWebApplicationFactory.AdministratorEmail, WrongPassword)]
        [InlineData("nobody@example.com", SqliteWebApplicationFactory.AdministratorPassword)]
        public async Task AWrongPasswordAndAnUnknownAddressGetTheSameSentence(string email, string password)
        {
            HttpResponseMessage answer = await FormPages.PostAsync(this.Client(), AdminAddresses.SignIn, Fields(email, password));

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            Assert.Contains(AccountRules.SignInFailedMessage, await FormPages.PageOf(answer));
        }

        // A password written back into the page would stand in its source, and in the
        // browser's copy of it.
        [Fact]
        public async Task TheEmailTypedComesBackAndThePasswordDoesNot()
        {
            HttpResponseMessage answer = await FormPages.PostAsync(this.Client(), AdminAddresses.SignIn, Fields(SqliteWebApplicationFactory.AdministratorEmail, WrongPassword));
            var page = await FormPages.PageOf(answer);

            Assert.Contains("value=\"" + SqliteWebApplicationFactory.AdministratorEmail + "\"", FormPages.FieldOf(page, "Form_Email"));
            Assert.DoesNotContain("value=", FormPages.FieldOf(page, "Form_Password"));
            Assert.DoesNotContain(WrongPassword, page);
        }

        [Fact]
        public async Task AnEmptyFormGetsAMessageUnderEachField()
        {
            HttpResponseMessage answer = await FormPages.PostAsync(this.Client(), AdminAddresses.SignIn, Fields(string.Empty, string.Empty));
            var page = await FormPages.PageOf(answer);

            FormPages.AssertWrong(page, "Form_Email", AccountRules.EmailRequiredMessage);
            FormPages.AssertWrong(page, "Form_Password", AccountRules.PasswordRequiredMessage);
            Assert.DoesNotContain(AccountRules.SignInFailedMessage, page);
        }

        [Fact]
        public async Task AnEmailThatIsNotAnAddressGetsItsMessage()
        {
            HttpResponseMessage answer = await FormPages.PostAsync(this.Client(), AdminAddresses.SignIn, Fields("owner@example", WrongPassword));
            var page = await FormPages.PageOf(answer);

            FormPages.AssertWrong(page, "Form_Email", AccountRules.EmailShapeMessage);
            Assert.Contains("value=\"owner@example\"", FormPages.FieldOf(page, "Form_Email"));
        }

        // Without the pause the password could be guessed at without end. Its own site, because
        // the pause would shut the other tests out of the shared one.
        [Fact]
        public async Task FiveWrongPasswordsPauseTheRightOneToo()
        {
            using var paused = new SqliteWebApplicationFactory();
            HttpClient client = paused.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            for (var i = 0; i < AccountRules.WrongPasswordsBeforePause; i++)
            {
                await FormPages.PostAsync(client, AdminAddresses.SignIn, Fields(SqliteWebApplicationFactory.AdministratorEmail, WrongPassword));
            }

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.SignIn, Fields(SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            Assert.Contains(AccountRules.SignInFailedMessage, await FormPages.PageOf(answer));
        }

        // Signing in lands on the address the browser first asked for, when it is one of this
        // site.
        [Fact]
        public async Task SigningInLandsWhereTheBrowserFirstAskedToGo()
        {
            HttpResponseMessage answer = await FormPages.PostAsync(this.Client(), AdminAddresses.SignIn + "?returnUrl=%2Fpricing", Fields(SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(SiteAddresses.Pricing, answer.Headers.Location.OriginalString);
        }

        // A link from elsewhere could carry an address of another site, and send the
        // administrator on from the real sign-in page to a copy of it.
        [Theory]
        [InlineData("https%3A%2F%2Fexample.com%2F")]
        [InlineData("%2F%2Fexample.com%2F")]
        public async Task AnAddressOfAnotherSiteInTheReturnAddressIsIgnored(string returnUrl)
        {
            HttpResponseMessage answer = await FormPages.PostAsync(this.Client(), AdminAddresses.SignIn + "?returnUrl=" + returnUrl, Fields(SqliteWebApplicationFactory.AdministratorEmail, SqliteWebApplicationFactory.AdministratorPassword));

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.Start, answer.Headers.Location.OriginalString);
        }

        // From the public pages the administrator needs a way back into the panel, and a visitor
        // must not be shown where its door is.
        [Fact]
        public async Task OnlyTheSignedInAdministratorSeesTheLinkToThePanel()
        {
            var link = "href=\"" + AdminAddresses.Start + "\"";

            var strangers = await this.Client().GetStringAsync(SiteAddresses.Home);
            var administrators = await (await this.server.SignedInClientAsync()).GetStringAsync(SiteAddresses.Home);

            Assert.DoesNotContain(link, strangers);
            Assert.Contains(link, administrators);
        }

        [Fact]
        public async Task ASignedInAdministratorIsSentFromTheSignInPageToTheDashboard()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await client.GetAsync(AdminAddresses.SignIn);

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.Start, answer.Headers.Location.OriginalString);
        }

        [Fact]
        public async Task SigningOutClosesThePanelAgain()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.Start, AdminAddresses.SignOut, new Dictionary<string, string>());

            Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
            Assert.Equal(AdminAddresses.SignIn, answer.Headers.Location.OriginalString);
            Assert.Contains(AccountRules.SignedOutMessage, await FormPages.PageOf(await client.GetAsync(AdminAddresses.SignIn)));

            HttpResponseMessage panel = await client.GetAsync(AdminAddresses.Start);
            Assert.Equal(HttpStatusCode.Redirect, panel.StatusCode);
            Assert.Equal(AdminAddresses.SignIn, panel.Headers.Location.AbsolutePath);
        }

        private static Dictionary<string, string> Fields(string email, string password)
        {
            return new Dictionary<string, string>
            {
                [EmailField] = email,
                [PasswordField] = password,
            };
        }

        private HttpClient Client()
        {
            return this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        }
    }
}
