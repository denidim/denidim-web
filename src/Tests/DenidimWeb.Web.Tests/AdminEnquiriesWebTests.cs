namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;

    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The enquiries in the admin panel, through the whole stack: what a visitor sent through the
    // contact form is what the panel shows, until it is deleted there. A stranger is sent to the sign-in page from every
    // address here by the gate's own test (AdministrationGateWebTests), which walks them all.
    public class AdminEnquiriesWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public AdminEnquiriesWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task TheListAndThePageOfOneShowWhatTheFormSent()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SendContactAsync(client, "shown@example.com", "When could you start?");

            var list = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Enquiries));
            HttpResponseMessage answer = await client.GetAsync(AdminAddresses.Enquiry(id));
            var page = await FormPages.PageOf(answer);

            Assert.Contains("aria-current=\"page\">Enquiries</a>", list);
            Assert.Contains("href=\"" + AdminAddresses.Enquiry(id) + "\"", list);
            Assert.Contains("<strong>Sam Taylor</strong><small>shown@example.com</small>", list);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            Assert.Contains("<h1>Sam Taylor</h1>", page);
            Assert.Contains("href=\"mailto:shown@example.com\"", page);
            Assert.Contains("href=\"tel:07700900123\">07700 900123</a>", page);
            Assert.Contains("When could you start?", page);
        }

        // Razor encodes what a visitor typed. Written into the page as it came, a message could
        // run a script in the administrator's browser, signed in to the panel.
        [Fact]
        public async Task AMessageTypedAsHtmlIsShownAsText()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SendContactAsync(client, "html@example.com", "Hello <b>there</b> <img src=x onerror=alert(1)>");

            var raw = await (await client.GetAsync(AdminAddresses.Enquiry(id))).Content.ReadAsStringAsync();

            Assert.DoesNotContain("<b>there</b>", raw);
            Assert.DoesNotContain("<img src=x", raw);
            Assert.Contains("&lt;b&gt;there&lt;/b&gt;", raw);
        }

        [Fact]
        public async Task ANumberWithNoEnquiryAnswersNotFound()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage answer = await client.GetAsync(AdminAddresses.Enquiry(999999));

            Assert.Equal(HttpStatusCode.NotFound, answer.StatusCode);
        }

        // The button on the enquiry's page leads to a page that asks, and its form deletes. The
        // public site has a controller of the same name: an admin action that led by an
        // action's name could land the browser on the public form instead of the panel's list.
        [Fact]
        public async Task ADeleteIsAskedOnAPageOfItsOwnThenTheEnquiryIsGoneAndTheBrowserIsOnThePanelsList()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SendContactAsync(client, "deleted@example.com", "Please forget me.");

            var details = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Enquiry(id)));
            var asks = await FormPages.PageOf(await client.GetAsync(AdminAddresses.DeleteEnquiry(id)));
            HttpResponseMessage deleted = await FormPages.PostAsync(client, AdminAddresses.DeleteEnquiry(id), new Dictionary<string, string>());

            Assert.Contains("href=\"" + AdminAddresses.DeleteEnquiry(id) + "\"", details);
            Assert.Contains("<h1>Delete this enquiry for good?</h1>", asks);
            Assert.Contains("deleted@example.com", asks);
            Assert.Equal(HttpStatusCode.Redirect, deleted.StatusCode);
            Assert.Equal(AdminAddresses.Enquiries, deleted.Headers.Location.OriginalString);
            Assert.StartsWith(AdminAddresses.Start + "/", deleted.Headers.Location.OriginalString);

            var list = await FormPages.PageOf(await client.GetAsync(deleted.Headers.Location));
            Assert.Contains(EnquiryRules.DeletedMessage, list);
            Assert.DoesNotContain("deleted@example.com", list);
            Assert.Equal(0, FormPages.RowsFrom(this.server, "deleted@example.com"));
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(AdminAddresses.Enquiry(id))).StatusCode);
        }

        // Signing in lands on the dashboard, so what is waiting is the first thing seen. It runs
        // on a site of its own, so the enquiries of the other tests are not in its count.
        [Fact]
        public async Task TheDashboardCountsTheEnquiriesAndEachFigureLeadsToTheList()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient client = await site.SignedInClientAsync();
            await SendContactAsync(site, client, "counted@example.com", "Do you build shops?");

            var dashboard = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Start));

            Assert.Contains("<span class=\"mono\">Enquiries</span><strong>1</strong>", dashboard);
            Assert.Contains("<span class=\"mono\">Email not sent</span><strong>0</strong>", dashboard);
            Assert.Contains("<span class=\"mono\">Over " + EnquiryRules.KeepMonths + " months</span><strong>0</strong>", dashboard);
            Assert.Equal(3, Regex.Matches(PageParts.Of(dashboard, "main"), "<a href=\"" + AdminAddresses.Enquiries + "\">").Count);
        }

        // Sent through the contact form, as a visitor sends it, and found by its address.
        private static async Task<int> SendContactAsync(SqliteWebApplicationFactory site, HttpClient client, string email, string message)
        {
            HttpResponseMessage sent = await FormPages.PostAsync(client, SiteAddresses.Contact, new Dictionary<string, string>
            {
                ["Form.Name"] = "Sam Taylor",
                ["Form.Email"] = email,
                ["Form.Phone"] = "07700 900123",
                ["Form.Message"] = message,
                ["Form.HeardAbout"] = string.Empty,
            });
            Assert.True(sent.IsSuccessStatusCode || sent.StatusCode == HttpStatusCode.Redirect, $"The form answered {(int)sent.StatusCode}.");

            using IServiceScope scope = site.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Enquiries.Single(enquiry => enquiry.Email == email).Id;
        }

        private Task<int> SendContactAsync(HttpClient client, string email, string message)
        {
            return SendContactAsync(this.server, client, email, message);
        }
    }
}
