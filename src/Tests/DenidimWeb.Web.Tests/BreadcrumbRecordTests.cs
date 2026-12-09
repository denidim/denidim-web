namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Common;

    using Xunit;

    public class BreadcrumbRecordTests
    {
        [Fact]
        public void TheRecordIsABreadcrumbListWithItsContextFirst()
        {
            IReadOnlyDictionary<string, object> record = BreadcrumbRecord.Build(SiteBreadcrumbs.ForPricing());

            Assert.Equal("@context", record.Keys.First());
            Assert.Equal("https://schema.org", record["@context"]);
            Assert.Equal("BreadcrumbList", record["@type"]);
        }

        // The record is the trail the page shows: the same steps, in the same order, counted
        // from 1, each address written whole on the live site's.
        [Fact]
        public void EachStepIsTheTrailsStepWithItsPlaceAndItsWholeAddress()
        {
            var steps = (Dictionary<string, object>[])BreadcrumbRecord.Build(SiteBreadcrumbs.ForService("Online shop"))["itemListElement"];

            Assert.All(steps, step => Assert.Equal("ListItem", step["@type"]));
            Assert.Equal(new[] { 1, 2, 3 }, steps.Select(x => (int)x["position"]));
            Assert.Equal(new[] { "Home", "Services", "Online shop" }, steps.Select(x => (string)x["name"]));
            Assert.Equal(GlobalConstants.SiteUrl + "/", steps[0]["item"]);
            Assert.Equal(GlobalConstants.SiteUrl + "/services", steps[1]["item"]);
        }

        // The last step is the page itself, a name with no link on the page and no address in
        // the record.
        [Fact]
        public void TheLastStepHasNoAddress()
        {
            var steps = (Dictionary<string, object>[])BreadcrumbRecord.Build(SiteBreadcrumbs.ForService("Online shop"))["itemListElement"];

            Assert.False(steps.Last().ContainsKey("item"));
        }
    }
}
