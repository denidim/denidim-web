namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    using Xunit;

    // The list of services in the foot of every page, which comes from the database.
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
