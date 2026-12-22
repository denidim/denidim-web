namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // What a search engine reads before it reads any page: the list of pages and the note that
    // says where that list is.
    public class SeoWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        // The long dash, written by its number so that this file does not carry one.
        private const char LongDash = (char)0x2014;

        private readonly SqliteWebApplicationFactory server;

        public SeoWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // The pages that are one of their kind, and the pages kept in the database: a service,
        // a kind of business, an example and a place among them.
        [Fact]
        public async Task TheSitemapListsThePagesOfTheirOwnKindAndThoseKeptInTheDatabase()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/sitemap.xml");
            var xml = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/xml", response.Content.Headers.ContentType.MediaType);
            Assert.Contains("<loc>http://localhost/</loc>", xml);
            Assert.Contains("<loc>http://localhost/services</loc>", xml);
            Assert.Contains("<loc>http://localhost/pricing</loc>", xml);
            Assert.Contains("<loc>http://localhost/work</loc>", xml);
            Assert.Contains("<loc>http://localhost/about</loc>", xml);
            Assert.Contains("<loc>http://localhost/how-it-works</loc>", xml);
            Assert.Contains("<loc>http://localhost/faq</loc>", xml);
            Assert.Contains("<loc>http://localhost/terms</loc>", xml);
            Assert.Contains("<loc>http://localhost/privacy</loc>", xml);
            Assert.Contains("<loc>http://localhost/cookies</loc>", xml);
            Assert.Contains("<loc>http://localhost/free-homepage-design</loc>", xml);
            Assert.Contains("<loc>http://localhost/contact</loc>", xml);
            Assert.Contains("<loc>http://localhost/services/bespoke-booking-system</loc>", xml);
            Assert.Contains("<loc>http://localhost/websites-for/garages</loc>", xml);
            Assert.Contains("<loc>http://localhost/work/plumbing-handyman-surrey</loc>", xml);
            Assert.Contains("<loc>http://localhost/web-design/surrey</loc>", xml);
        }

        // A search engine that is sent to "not found", or sent on somewhere else, learns to
        // trust the list less. Redirects are not followed here, so one would fail the test.
        [Fact]
        public async Task EveryAddressInTheSitemapOpens()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            var failing = new List<string>();

            foreach (var path in Paths(await client.GetStringAsync("/sitemap.xml")))
            {
                HttpResponseMessage page = await client.GetAsync(path);

                if (page.StatusCode != HttpStatusCode.OK)
                {
                    failing.Add(path + " answered " + (int)page.StatusCode);
                }
            }

            Assert.Empty(failing);
        }

        // No text a visitor reads carries a long dash, whether it stands in a view or came from
        // the database. A page that has one is named here, so the sentence can be rewritten.
        [Fact]
        public async Task NoPageInTheSitemapCarriesALongDash()
        {
            HttpClient client = this.server.CreateClient();

            var failing = new List<string>();

            foreach (var path in Paths(await client.GetStringAsync("/sitemap.xml")))
            {
                var html = WebUtility.HtmlDecode(await client.GetStringAsync(path));

                if (html.Contains(LongDash))
                {
                    failing.Add(path);
                }
            }

            Assert.Empty(failing);
        }

        [Fact]
        public async Task NoAddressIsListedTwice()
        {
            HttpClient client = this.server.CreateClient();

            List<string> paths = Paths(await client.GetStringAsync("/sitemap.xml"));

            Assert.Equal(paths.Count, paths.Distinct().Count());
        }

        // The footer links every page a visitor is meant to find. Each of them is one a search
        // engine should find too.
        [Fact]
        public async Task EveryLinkInTheFooterIsInTheSitemap()
        {
            HttpClient client = this.server.CreateClient();

            List<string> paths = Paths(await client.GetStringAsync("/sitemap.xml"));
            var foot = PageParts.Of(await client.GetStringAsync("/"), "footer");

            List<string> linked = Regex
                .Matches(foot, "href=\"(/[^\"]*)\"")
                .Select(match => match.Groups[1].Value)
                .Distinct()
                .ToList();

            Assert.NotEmpty(linked);
            Assert.Empty(linked.Except(paths));
        }

        // A kind of business hidden in the admin panel answers "not found", so it leaves the
        // list. The page of reviews opens with the first review shown, so it joins.
        [Fact]
        public async Task TheSitemapFollowsWhatTheDatabaseShows()
        {
            using var isolated = new SqliteWebApplicationFactory();
            HttpClient client = isolated.CreateClient();

            List<string> before = Paths(await client.GetStringAsync("/sitemap.xml"));

            Assert.Contains("/websites-for/artists", before);
            Assert.DoesNotContain("/reviews", before);

            using (IServiceScope scope = isolated.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                Sector artists = await database.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Artists);
                artists.IsVisible = false;

                database.Reviews.Add(new Review
                {
                    AuthorName = "Sam Taylor",
                    Town = "Epsom",
                    Job = "Website",
                    Text = "Good work.",
                    GivenOn = new DateOnly(2026, 12, 1),
                    IsVisible = true,
                });

                await database.SaveChangesAsync();
            }

            List<string> after = Paths(await client.GetStringAsync("/sitemap.xml"));

            Assert.DoesNotContain("/websites-for/artists", after);
            Assert.Contains("/websites-for/garages", after);
            Assert.Contains("/reviews", after);
        }

        [Fact]
        public async Task RobotsTxtPointsAtTheLiveSitesSitemap()
        {
            HttpClient client = this.server.CreateClient();

            var robots = await client.GetStringAsync("/robots.txt");

            Assert.Contains("Sitemap: https://denidimweb.co.uk/sitemap.xml", robots);
        }

        // The address of each page the sitemap lists, without the scheme and the host.
        private static List<string> Paths(string xml)
        {
            return Regex
                .Matches(xml, "<loc>([^<]*)</loc>")
                .Select(match => new Uri(match.Groups[1].Value).AbsolutePath)
                .ToList();
        }
    }
}
