namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Web.Areas.Administration.Controllers;

    using Microsoft.AspNetCore.Mvc.ActionConstraints;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The admin panel is closed to everyone but the administrator, and out of search results.
    // Microsoft has no setting that closes a whole area, so these tests read every action of the
    // panel from the site itself: a controller added later that forgets its base class, or its
    // area, fails here.
    public class AdministrationGateWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public AdministrationGateWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // A controller in the panel's folder that inherits anything else is open to whoever is
        // signed in; one without the area answers at an address of the public site. The door is
        // the one controller that has to open for a stranger.
        [Fact]
        public void EveryControllerOfThePanelButTheDoorIsInItsAreaAndOnItsBase()
        {
            List<ControllerActionDescriptor> actions = this.PanelActions();

            Assert.NotEmpty(actions);
            Assert.All(actions, action =>
            {
                Assert.Equal(AdministrationController.AreaName, action.RouteValues["area"]);
                if (!IsTheDoor(action))
                {
                    Assert.True(action.ControllerTypeInfo.IsSubclassOf(typeof(AdministrationController)), action.DisplayName);
                }
            });
        }

        // Sent to the sign-in page with a 302, the way a browser is taken there. Since .NET 10 a
        // closed address of some kinds answers 401 instead, which leaves a browser on a blank
        // page; a page of the panel must not be one of them.
        [Fact]
        public async Task EveryAddressOfThePanelSendsAStrangerToTheSignInPage()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            LinkGenerator links = this.server.Services.GetRequiredService<LinkGenerator>();

            foreach (ControllerActionDescriptor action in this.PanelActions().Where(action => !IsTheDoor(action)))
            {
                var values = new RouteValueDictionary { ["area"] = AdministrationController.AreaName };
                if (action.Parameters.Any(parameter => parameter.Name == "id"))
                {
                    values["id"] = 1;
                }

                var address = links.GetPathByAction(action.ActionName, action.ControllerName, values);
                var method = action.ActionConstraints?.OfType<HttpMethodActionConstraint>().SelectMany(constraint => constraint.HttpMethods).FirstOrDefault() ?? "GET";

                HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), address));

                Assert.True(response.StatusCode == HttpStatusCode.Redirect, $"{method} {address} answered {(int)response.StatusCode}.");
                Assert.Equal(AdminAddresses.SignIn, response.Headers.Location.AbsolutePath);
            }
        }

        [Fact]
        public async Task TheDashboardIsTheStartOfThePanel()
        {
            LinkGenerator links = this.server.Services.GetRequiredService<LinkGenerator>();

            var address = links.GetPathByAction("Index", "Dashboard", new { area = AdministrationController.AreaName });

            Assert.Equal(AdminAddresses.Start, address);
            HttpResponseMessage response = await this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false })
                .GetAsync(AdminAddresses.Start);
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }

        // The header keeps the panel out of search results. robots.txt must not name the panel:
        // a search engine kept off a page never reads its noindex, and may still list the
        // address it was kept off.
        [Fact]
        public async Task ThePanelsAnswersCarryNoindexAndRobotsTxtDoesNotNameThePanel()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            HttpResponseMessage panel = await client.GetAsync(AdminAddresses.Start);
            HttpResponseMessage door = await client.GetAsync(AdminAddresses.SignIn);
            HttpResponseMessage home = await client.GetAsync("/");
            var robots = await client.GetStringAsync("/robots.txt");

            Assert.Equal("noindex, nofollow", string.Join(", ", panel.Headers.GetValues("X-Robots-Tag")));
            Assert.Equal(HttpStatusCode.OK, door.StatusCode);
            Assert.Equal("noindex, nofollow", string.Join(", ", door.Headers.GetValues("X-Robots-Tag")));
            Assert.False(home.Headers.Contains("X-Robots-Tag"));
            Assert.DoesNotContain("administration", robots, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsTheDoor(ControllerActionDescriptor action)
        {
            return action.ControllerTypeInfo.AsType() == typeof(AccessController);
        }

        // Every action of a controller in the panel's folder, whatever it inherits.
        private List<ControllerActionDescriptor> PanelActions()
        {
            var folder = typeof(AdministrationController).Namespace;

            return this.server.Services.GetRequiredService<IActionDescriptorCollectionProvider>()
                .ActionDescriptors.Items
                .OfType<ControllerActionDescriptor>()
                .Where(action => action.ControllerTypeInfo.Namespace == folder)
                .ToList();
        }
    }
}
