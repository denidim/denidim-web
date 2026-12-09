namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Reviews;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    using Xunit;

    // The lists of services and of kinds of business in the foot of every page, which come from
    // the database.
    public class FooterWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public FooterWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // A service renamed or hidden in the admin panel has to change in the footer too. A list
        // written out in the view would go on showing the old name and linking a page that is
        // no longer there.
        [Fact]
        public async Task TheFooterListsTheServicesAsTheDatabaseHasThem()
        {
            HttpClient client = this.server.CreateClient();

            using (IServiceScope scope = this.server.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                Service shop = await database.Services.SingleAsync(x => x.Slug == "online-shop");
                shop.Name = "A shop that sells online";

                Service social = await database.Services.SingleAsync(x => x.Slug == "social-media-management");
                social.IsVisible = false;

                await database.SaveChangesAsync();
            }

            var foot = PageParts.Of(await client.GetStringAsync("/"), "footer");

            Assert.Contains("<a href=\"/services/online-shop\">A shop that sells online</a>", foot);
            Assert.DoesNotContain("Online shop", foot);
            Assert.DoesNotContain("/services/social-media-management", foot);
            Assert.Contains("<a href=\"/services/local-seo\">Local SEO</a>", foot);
        }

        // The kinds of business were written out in the view, and Garages was left off when its
        // example was added. From the database the list follows the kinds as they are: a kind
        // hidden in the admin panel goes, a renamed one changes, and the rest stay in their
        // order.
        [Fact]
        public async Task TheFooterListsTheKindsOfBusinessAsTheDatabaseHasThem()
        {
            HttpClient client = this.server.CreateClient();

            var foot = PageParts.Of(await client.GetStringAsync("/"), "footer");

            Assert.Equal(
                new[]
                {
                    "/websites-for/tradesmen",
                    "/websites-for/plumbers",
                    "/websites-for/garages",
                    "/websites-for/carpet-cleaners",
                    "/websites-for/salons",
                    "/websites-for/shops",
                    "/websites-for/artists",
                    "/websites-for/consultancies",
                },
                Regex.Matches(foot, "href=\"(/websites-for/[^\"]*)\"").Select(match => match.Groups[1].Value));
            Assert.Contains("<a href=\"/websites-for/garages\">Garages</a>", foot);

            using (IServiceScope scope = this.server.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                Sector artists = await database.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Artists);
                artists.IsVisible = false;

                Sector salons = await database.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Salons);
                salons.Name = "Salons";

                await database.SaveChangesAsync();
            }

            var after = PageParts.Of(await client.GetStringAsync("/"), "footer");

            Assert.DoesNotContain("/websites-for/artists", after);
            Assert.Contains("<a href=\"/websites-for/salons\">Salons</a>", after);
            Assert.Contains("<a href=\"/websites-for/garages\">Garages</a>", after);
        }

        // The footer is on every page, the status pages among them. If reading the services
        // could fail a page, a database that is down would take the page that says so down with
        // it, and the visitor would get the browser's blank error screen.
        [Fact]
        public async Task APageIsStillShownWhenTheServicesCannotBeRead()
        {
            // Not a developer's machine: there a failure shows the developer's own page of
            // details, and a visitor never sees that one.
            using WebApplicationFactory<Program> broken = this.server.WithWebHostBuilder(builder => builder
                .UseEnvironment(Environments.Staging)
                .ConfigureTestServices(services => services.AddTransient<IServicesService, ServicesThatCannotBeRead>()));
            HttpClient client = broken.CreateClient();

            // The home page lists the services itself, so without them it cannot be drawn. What
            // comes in its place is the site's own page that says something broke, in the frame.
            HttpResponseMessage home = await client.GetAsync("/");
            var foot = PageParts.Of(await home.Content.ReadAsStringAsync(), "footer");

            Assert.Equal(HttpStatusCode.InternalServerError, home.StatusCode);
            Assert.DoesNotContain("href=\"/services/", foot);
            Assert.Contains("href=\"mailto:" + GlobalConstants.ContactEmail + "\"", foot);

            // The site's own page for an address that is not there wears the same footer.
            var request = new HttpRequestMessage(HttpMethod.Get, "/no-such-page");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));
            HttpResponseMessage notFound = await client.SendAsync(request);

            Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
            Assert.Contains("href=\"/pricing\"", PageParts.Of(await notFound.Content.ReadAsStringAsync(), "footer"));
        }

        // The kinds are read on their own. If only they fail, the page and the rest of its
        // footer are shown, without the kinds.
        [Fact]
        public async Task APageIsStillShownWhenTheKindsCannotBeRead()
        {
            using WebApplicationFactory<Program> broken = this.server.WithWebHostBuilder(builder => builder
                .UseEnvironment(Environments.Staging)
                .ConfigureTestServices(services => services.AddTransient<ISectorsService, SectorsThatCannotBeRead>()));
            HttpClient client = broken.CreateClient();

            HttpResponseMessage pricing = await client.GetAsync("/pricing");
            var foot = PageParts.Of(await pricing.Content.ReadAsStringAsync(), "footer");

            Assert.Equal(HttpStatusCode.OK, pricing.StatusCode);
            Assert.DoesNotContain("href=\"/websites-for/", foot);
            Assert.Contains("href=\"/services/local-seo\"", foot);
        }

        [Fact]
        public async Task TheFooterListsTheActivePlacesAndStaysUpWhenPlacesOrReviewsFail()
        {
            HttpClient client = this.server.CreateClient();

            var foot = PageParts.Of(await client.GetStringAsync("/"), "footer");
            Assert.Contains("<a href=\"/web-design/surrey\">Web design in Surrey</a>", foot);

            using WebApplicationFactory<Program> broken = this.server.WithWebHostBuilder(builder => builder
                .UseEnvironment(Environments.Staging)
                .ConfigureTestServices(services =>
                {
                    services.AddTransient<IPlacesService, PlacesThatCannotBeRead>();
                    services.AddTransient<IReviewsService, ReviewsThatCannotBeRead>();
                }));
            HttpClient brokenClient = broken.CreateClient();

            HttpResponseMessage pricing = await brokenClient.GetAsync("/pricing");
            var brokenFoot = PageParts.Of(await pricing.Content.ReadAsStringAsync(), "footer");

            Assert.Equal(HttpStatusCode.OK, pricing.StatusCode);
            Assert.DoesNotContain("href=\"/web-design/", brokenFoot);
            Assert.DoesNotContain("href=\"/reviews\"", brokenFoot);
        }

        private sealed class PlacesThatCannotBeRead : IPlacesService
        {
            public Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }
        }

        private sealed class ReviewsThatCannotBeRead : IReviewsService
        {
            public Task<bool> HasAnyAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }

            public Task<IReadOnlyList<ReviewCardViewModel>> GetAllAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }

            public Task<IReadOnlyList<ReviewCardViewModel>> GetForPlaceAsync(string placeSlug)
            {
                throw new InvalidOperationException("The database does not answer.");
            }
        }

        // Stands for a database that does not answer.
        private sealed class SectorsThatCannotBeRead : ISectorsService
        {
            public Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }

            public Task<IReadOnlyList<PageLinkViewModel>> GetLinksForServiceAsync(string serviceSlug)
            {
                throw new InvalidOperationException("The database does not answer.");
            }
        }

        // Stands for a database that does not answer.
        private sealed class ServicesThatCannotBeRead : IServicesService
        {
            public Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }

            public Task<ServiceListViewModel> GetListAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }

            public Task<ServicePricesViewModel> GetPricesAsync()
            {
                throw new InvalidOperationException("The database does not answer.");
            }
        }
    }
}
