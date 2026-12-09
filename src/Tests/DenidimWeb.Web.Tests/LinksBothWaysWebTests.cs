namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Places;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The search plan's rule of links both ways, over every kind of business, example site and
    // service the site starts with: a kind leads to its examples and its services, an example to
    // its kinds and its service, a service to its examples and its kinds, and each is led back
    // to. A link that ran one way only would leave a page that a visitor, or a search engine,
    // reaches and cannot follow back.
    public class LinksBothWaysWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public LinksBothWaysWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task EveryLinkBetweenAKindAnExampleAndAServiceRunsBothWays()
        {
            HttpClient client = this.server.CreateClient();

            List<(string From, string To)> pairs = await this.PairsAsync();
            Dictionary<string, HashSet<string>> links = await LinksAsync(client, pairs.SelectMany(x => new[] { x.From, x.To }).Distinct());

            // Every pair the database holds is a link, both ways.
            foreach ((string from, string to) in pairs)
            {
                Assert.True(links[from].Contains(to), from + " does not lead to " + to + ".");
                Assert.True(links[to].Contains(from), to + " does not lead back to " + from + ".");
            }

            // And no page leads to another of them that does not lead back.
            foreach (KeyValuePair<string, HashSet<string>> page in links)
            {
                foreach (string to in page.Value)
                {
                    Assert.True(
                        links.TryGetValue(to, out HashSet<string> back) && back.Contains(page.Key),
                        page.Key + " leads to " + to + ", which does not lead back.");
                }
            }
        }

        [Fact]
        public async Task EveryLinkBetweenAPlaceAndItsExamplesRunsBothWays()
        {
            HttpClient client = this.server.CreateClient();

            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            List<Place> places = await database.Places
                .Where(PlacePageRule.HasPage)
                .Include(x => x.PortfolioProjects.Where(p => p.IsVisible))
                .ToListAsync();

            Assert.NotEmpty(places);

            foreach (Place place in places)
            {
                string placeAddress = SiteAddresses.Place(place.Slug);
                string placeMain = PageParts.Of(await client.GetStringAsync(placeAddress), "main");

                foreach (PortfolioProject project in place.PortfolioProjects)
                {
                    string projectAddress = SiteAddresses.Example(project.Slug);
                    string projectMain = PageParts.Of(await client.GetStringAsync(projectAddress), "main");

                    Assert.Contains("href=\"" + projectAddress + "\"", placeMain);
                    Assert.Contains("href=\"" + placeAddress + "\"", projectMain);
                }
            }
        }

        // What each page leads to: the links in the page itself, not in the menu or the footer,
        // which lead everywhere. A link to a page of the same kind, a step of the ladder for
        // one, is not one of the pairs.
        private static async Task<Dictionary<string, HashSet<string>>> LinksAsync(HttpClient client, IEnumerable<string> pages)
        {
            var links = new Dictionary<string, HashSet<string>>();

            foreach (string page in pages)
            {
                HttpResponseMessage response = await client.GetAsync(page);
                Assert.True(response.StatusCode == HttpStatusCode.OK, page + " answers " + (int)response.StatusCode + ".");

                string main = PageParts.Of(await response.Content.ReadAsStringAsync(), "main");
                links[page] = Regex.Matches(main, "href=\"(/(?:websites-for|work|services)/[a-z0-9-]+)\"")
                    .Select(x => x.Groups[1].Value)
                    .Where(x => KindOf(x) != KindOf(page))
                    .ToHashSet();
            }

            return links;
        }

        // "/work/" for "/work/three-ramps-garage".
        private static string KindOf(string address)
        {
            return address.Substring(0, address.IndexOf('/', 1) + 1);
        }

        // Every pair the database holds, as the addresses of its two pages: a kind and each of
        // its examples, a kind and each of its services, an example and its service.
        private async Task<List<(string From, string To)>> PairsAsync()
        {
            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var pairs = new List<(string From, string To)>();

            List<Sector> sectors = await database.Sectors
                .Include(x => x.PortfolioProjects)
                .Include(x => x.Services)
                .AsSplitQuery()
                .ToListAsync();
            foreach (Sector sector in sectors)
            {
                pairs.AddRange(sector.PortfolioProjects.Select(x => (SiteAddresses.Sector(sector.Slug), SiteAddresses.Example(x.Slug))));
                pairs.AddRange(sector.Services.Select(x => (SiteAddresses.Sector(sector.Slug), SiteAddresses.Service(x.Slug))));
            }

            List<PortfolioProject> projects = await database.PortfolioProjects
                .Include(x => x.Services)
                .ToListAsync();
            foreach (PortfolioProject project in projects)
            {
                pairs.AddRange(project.Services.Select(x => (SiteAddresses.Example(project.Slug), SiteAddresses.Service(x.Slug))));
            }

            // The site starts with eight kinds, seven examples and eight services, every one of
            // them tied to the others: an empty list would let the test pass on nothing.
            Assert.NotEmpty(pairs);

            return pairs;
        }
    }
}
