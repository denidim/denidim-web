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
        public void TheTrailOfTheAboutPageIsTheHomePageAndThenThePageItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForAbout();

            Assert.Equal(new[] { "Home", "About" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheTermsPageIsTheHomePageAndThenThePageItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForTerms();

            Assert.Equal(new[] { "Home", "Terms" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfThePrivacyPageIsTheHomePageAndThenPrivacy()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForPrivacy();

            Assert.Equal(new[] { "Home", "Privacy" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheCookiesPageIsTheHomePageAndThenCookies()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForCookies();

            Assert.Equal(new[] { "Home", "Cookies" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheHowItWorksPageIsTheHomePageAndThenHowItGoes()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForHowItWorks();

            Assert.Equal(new[] { "Home", "How it goes" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheQuestionsPageIsTheHomePageAndThenThePageItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForFaq();

            Assert.Equal(new[] { "Home", "Questions" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheReviewsPageIsTheHomePageAndThenThePageItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForReviews();

            Assert.Equal(new[] { "Home", "Reviews" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfAPlacePageLeadsFromTheHomePage()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForPlace("Surrey");

            Assert.Equal(new[] { "Home", "Web design in Surrey" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheContactPageIsTheHomePageAndThenThePageItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForContact();

            Assert.Equal(new[] { "Home", "Contact" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheConceptsPageIsTheHomePageAndThenThePageItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForConcept();

            Assert.Equal(new[] { "Home", "Free homepage concept" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheListOfServicesIsTheHomePageAndThenTheListItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForServices();

            Assert.Equal(new[] { "Home", "Services" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        [Fact]
        public void TheTrailOfTheListOfExampleSitesIsTheHomePageAndThenTheListItself()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForWork();

            Assert.Equal(new[] { "Home", "Example sites" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", null }, trail.Select(x => x.Address));
        }

        // Without the list in the middle, a visitor on an example's page would have no way up
        // to the other examples but the menu.
        [Fact]
        public void AnExamplesTrailLeadsFromTheHomePageThroughTheListOfExampleSites()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForExample("Three Ramps Garage");

            Assert.Equal(new[] { "Home", "Example sites", "Three Ramps Garage" }, trail.Select(x => x.Name));
            Assert.Equal(new[] { "/", "/work", null }, trail.Select(x => x.Address));
        }

        // No page lists the kinds of business, so there is no step between. The kind's name
        // reads on from "Websites for", as the footer's heading does.
        [Fact]
        public void AKindsTrailLeadsStraightFromTheHomePage()
        {
            IReadOnlyList<BreadcrumbViewModel> trail = SiteBreadcrumbs.ForSector("Plumbers and heating");

            Assert.Equal(new[] { "Home", "Websites for plumbers and heating" }, trail.Select(x => x.Name));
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
