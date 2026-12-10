namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // The count of what visitors do, through the whole stack: what a visitor's browser sends
    // reaches the dashboard and ours does not, the switch on /cookies leaves a browser out and
    // puts it back, the dashboard's button, and the two tables with their periods.
    public class SiteCountsWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Computer = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36";

        private readonly SqliteWebApplicationFactory server;

        public SiteCountsWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // A site of its own, so that no other test's count is in its figures.
        [Fact]
        public async Task WhatAVisitorsBrowserSendsIsOnTheDashboardAndOursIsNot()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient visitor = VisitorOf(site);
            HttpClient ours = await site.SignedInClientAsync();
            ours.DefaultRequestHeaders.UserAgent.ParseAdd(Computer);

            Assert.Equal(HttpStatusCode.NoContent, (await SendAsync(visitor, "visit")).StatusCode);
            await SendAsync(visitor, "email");
            await SendAsync(ours, "visit");
            await SendAsync(ours, "email");

            var dashboard = await FormPages.PageOf(await ours.GetAsync(AdminAddresses.Start));
            Assert.Equal(1, Figure(dashboard, "Visits on a computer"));
            Assert.Equal(1, Figure(dashboard, "Email address tapped"));
            Assert.Equal(0, Figure(dashboard, "Visits on a phone"));
        }

        // The law asks that a browser whose user objected is no longer accessed for the count:
        // it is not sent the script, and what still reaches the count from it is left out.
        [Fact]
        public async Task ABrowserThatSwitchedTheCountOffIsLeftOutUntilItSwitchesItBackOn()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient visitor = VisitorOf(site);
            HttpClient ours = await site.SignedInClientAsync();

            Assert.Contains("data-count=\"" + SiteAddresses.Count + "\"", await visitor.GetStringAsync("/"));

            var off = await FormPages.PageOf(await FormPages.PostAsync(visitor, SiteAddresses.Cookies, SiteAddresses.CountOff, new Dictionary<string, string>()));
            Assert.Contains("<p>Visits from this browser are not counted.</p>", off);
            Assert.Contains(">Count my visits again</button>", off);
            Assert.DoesNotContain("data-count=", await visitor.GetStringAsync("/"));
            await SendAsync(visitor, "visit");
            Assert.Equal(0, Figure(await FormPages.PageOf(await ours.GetAsync(AdminAddresses.Start)), "Visits on a computer"));

            var on = await FormPages.PageOf(await FormPages.PostAsync(visitor, SiteAddresses.Cookies, SiteAddresses.CountOn, new Dictionary<string, string>()));
            Assert.Contains(">Don't count my visits</button>", on);
            Assert.Contains("data-count=\"" + SiteAddresses.Count + "\"", await visitor.GetStringAsync("/"));
            await SendAsync(visitor, "visit");
            Assert.Equal(1, Figure(await FormPages.PageOf(await ours.GetAsync(AdminAddresses.Start)), "Visits on a computer"));
        }

        // A browser that opens the panel is ours, and left out from then on. The button under the
        // first table puts it back once signed out, and takes it out again.
        [Fact]
        public async Task TheDashboardsButtonPutsOurBrowserIntoTheCountAndTakesItOut()
        {
            HttpClient ours = await this.server.SignedInClientAsync();

            var first = await FormPages.PageOf(await ours.GetAsync(AdminAddresses.Start));
            Assert.Contains("<span>This browser is not counted.</span>", first);
            Assert.Contains(">Count this browser</button>", first);

            HttpResponseMessage putBack = await FormPages.PostAsync(ours, AdminAddresses.Start, AdminAddresses.CountThisBrowser, new Dictionary<string, string>());
            Assert.Equal(HttpStatusCode.Redirect, putBack.StatusCode);
            Assert.Equal(AdminAddresses.Dashboard(false, false, AdminAddresses.VisitorsTable), putBack.Headers.Location.OriginalString);
            var counted = await FormPages.PageOf(await ours.GetAsync(AdminAddresses.Start));
            Assert.Contains("<span>This browser is counted.</span>", counted);
            Assert.Contains(">Don't count this browser</button>", counted);

            await FormPages.PostAsync(ours, AdminAddresses.Start, AdminAddresses.DontCountThisBrowser, new Dictionary<string, string>());
            var leftOut = await FormPages.PageOf(await ours.GetAsync(AdminAddresses.Start));
            Assert.Contains("<span>This browser is not counted.</span>", leftOut);
        }

        // The pages of a browser signed in to the panel carry no counting script.
        [Fact]
        public async Task ASignedInBrowserIsNotSentTheScript()
        {
            HttpClient ours = await this.server.SignedInClientAsync();

            Assert.DoesNotContain("data-count=", await ours.GetStringAsync("/"));
        }

        [Fact]
        public async Task TheDashboardShowsBothTablesForTheLast30Days()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            var dashboard = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Start));

            Assert.Contains("<h2 id=\"visitors-heading\">What visitors did</h2>", dashboard);
            Assert.Contains("<th scope=\"row\">Email address tapped</th>", dashboard);
            Assert.Contains("A visit is a page reached from outside the site, so the same person coming back is counted again.", dashboard);
            Assert.Contains("<h2 id=\"heard-about-heading\">How people heard about us</h2>", dashboard);
            Assert.Contains("<th scope=\"row\">Not said</th>", dashboard);

            Assert.Contains(Link(AdminAddresses.Dashboard(false, false, AdminAddresses.VisitorsTable), current: true, "Last 30 days"), dashboard);
            Assert.Contains(Link(AdminAddresses.Dashboard(true, false, AdminAddresses.VisitorsTable), current: false, "Since counting began"), dashboard);
        }

        // Each table keeps its own period when the other's is changed: a link to one period of a
        // table carries the period the other table is shown for.
        [Fact]
        public async Task EachTableKeepsItsOwnPeriodWhenTheOthersIsChanged()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            var dashboard = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Start + "?" + AdminAddresses.VisitsPeriod + "=" + AdminAddresses.SinceCountBegan));

            Assert.Contains(Link(AdminAddresses.Dashboard(true, false, AdminAddresses.VisitorsTable), current: true, "Since counting began"), dashboard);
            Assert.Contains(Link(AdminAddresses.Dashboard(false, false, AdminAddresses.VisitorsTable), current: false, "Last 30 days"), dashboard);
            Assert.Contains(Link(AdminAddresses.Dashboard(true, false, AdminAddresses.HeardAboutTable), current: true, "Last 30 days"), dashboard);
            Assert.Contains(Link(AdminAddresses.Dashboard(true, true, AdminAddresses.HeardAboutTable), current: false, "Since counting began"), dashboard);
        }

        // A person's browser on a computer, as the page script's requests come from it. A
        // browser that does not say what it is counts as a robot.
        private static HttpClient VisitorOf(SqliteWebApplicationFactory site)
        {
            HttpClient visitor = site.CreateClient();
            visitor.DefaultRequestHeaders.UserAgent.ParseAdd(Computer);
            return visitor;
        }

        private static Task<HttpResponseMessage> SendAsync(HttpClient client, string what)
        {
            return client.PostAsync(SiteAddresses.Count, new FormUrlEncodedContent(new Dictionary<string, string> { ["what"] = what }));
        }

        // The number in a row of a table of the dashboard.
        private static int Figure(string dashboard, string label)
        {
            Match row = Regex.Match(dashboard, "<th scope=\"row\">" + Regex.Escape(label) + "</th>\\s*<td>(\\d+)</td>");
            Assert.True(row.Success, "The dashboard has no row " + label + ".");
            return int.Parse(row.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        // A period link as the page writes it, read back as text (FormPages.PageOf).
        private static string Link(string address, bool current, string text)
        {
            return "<a href=\"" + address + "\"" + (current ? " aria-current=\"true\"" : string.Empty) + ">" + text + "</a>";
        }
    }
}
