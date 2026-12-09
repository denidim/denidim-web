namespace DenidimWeb.Web.Tests
{
    using Xunit;

    public class SiteAddressesTests
    {
        // An example's page stands under the list of examples. Its address is kept for good once
        // it is public, so a change here would break every link to it from outside.
        [Fact]
        public void AnExamplesPageStandsUnderTheListOfExampleSites()
        {
            Assert.Equal("/work", SiteAddresses.Work);
            Assert.Equal("/work/three-ramps-garage", SiteAddresses.Example("three-ramps-garage"));
        }

        // The two forms and the page on privacy keep their addresses for good. Every button of
        // the site leads to the first, and a link from outside would break with a change here.
        [Fact]
        public void TheFormsAndThePrivacyPageKeepTheirAddresses()
        {
            Assert.Equal("/free-homepage-design", SiteAddresses.Concept);
            Assert.Equal("/contact", SiteAddresses.Contact);
            Assert.Equal("/privacy", SiteAddresses.Privacy);
            Assert.Equal("/cookies", SiteAddresses.Cookies);
            Assert.Equal("/about", SiteAddresses.About);
            Assert.Equal("/terms", SiteAddresses.Terms);
            Assert.Equal("/how-it-works", SiteAddresses.HowItWorks);
            Assert.Equal("/faq", SiteAddresses.Faq);
            Assert.Equal("/reviews", SiteAddresses.Reviews);
            Assert.Equal("/web-design/surrey", SiteAddresses.Place("surrey"));
        }
    }
}
