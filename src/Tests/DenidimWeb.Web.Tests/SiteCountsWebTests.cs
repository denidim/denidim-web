namespace DenidimWeb.Web.Tests
{
    using System.Net.Http;
    using System.Threading.Tasks;

    using Xunit;

    // The count of what visitors do, through the whole stack: the dashboard's two tables and
    // their periods.
    public class SiteCountsWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public SiteCountsWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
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

        // A period link as the page writes it, read back as text (FormPages.PageOf).
        private static string Link(string address, bool current, string text)
        {
            return "<a href=\"" + address + "\"" + (current ? " aria-current=\"true\"" : string.Empty) + ">" + text + "</a>";
        }
    }
}
