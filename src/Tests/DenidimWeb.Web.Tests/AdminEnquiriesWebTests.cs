namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Data;

    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The enquiries in the admin panel, through the whole stack: what a visitor sent through the
    // contact form is what the panel shows. A stranger is sent to the sign-in page from every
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

        // Sent through the contact form, as a visitor sends it, and found by its address.
        private async Task<int> SendContactAsync(HttpClient client, string email, string message)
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

            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Enquiries.Single(enquiry => enquiry.Email == email).Id;
        }
    }
}
