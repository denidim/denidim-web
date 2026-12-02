namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Web.ViewModels;

    using Xunit;

    public class SiteBreadcrumbsTests
    {
        [Fact]
        public void TheTrailOfTheListOfPricesIsTheHomePageAndThenTheListItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForPricing();

            Assert.Equal(new[] { "Home", "Pricing" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheListOfServicesIsTheHomePageAndThenTheListItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForServices();

            Assert.Equal(new[] { "Home", "Services" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        // The trail is the way back up from a service's page. Its last step is the page the
        // visitor is on: a link there would lead to where they already are.
        [Fact]
        public void AServicesTrailLeadsFromTheHomePageThroughTheListOfServices()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForService("Online shop");

            Assert.Equal(new[] { "Home", "Services", "Online shop" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", "/services", null }, trail.Select(x => x.Address));
        }
    }
}
