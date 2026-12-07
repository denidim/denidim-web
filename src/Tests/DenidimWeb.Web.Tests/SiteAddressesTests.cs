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
    }
}
