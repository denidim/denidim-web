namespace DenidimWeb.Services.Data.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Business;

    using Xunit;

    // The two records the home page writes for Google: the business and the site.
    public class BusinessRecordTests
    {
        // "@context" says how the rest is read, so it comes first.
        [Fact]
        public void TheBusinessIsAnOrganizationWithItsContextFirst()
        {
            IReadOnlyDictionary<string, object> record = new BusinessRecord().BuildOrganization();

            Assert.Equal("@context", record.Keys.First());
            Assert.Equal("https://schema.org", record["@context"]);
            Assert.Equal("Organization", record["@type"]);
            Assert.Equal(GlobalConstants.SiteUrl + "/#business", record["@id"]);
        }

        // The record says what the footer of every page says, from the same constants.
        [Fact]
        public void TheNameTheAddressAndTheContactDetailsComeFromTheConstants()
        {
            IReadOnlyDictionary<string, object> record = new BusinessRecord().BuildOrganization();

            Assert.Equal(GlobalConstants.SystemName, record["name"]);
            Assert.Equal(GlobalConstants.ShortName, record["alternateName"]);
            Assert.Equal(GlobalConstants.SiteUrl + "/", record["url"]);
            Assert.Equal(GlobalConstants.SiteUrl + "/icon-512.png", record["logo"]);
            Assert.Equal(GlobalConstants.ContactEmail, record["email"]);
            Assert.Equal(GlobalConstants.ContactPhoneNumber, record["telephone"]);
        }

        // A business run from home shows no street address, and names no profile it does not
        // have yet.
        [Fact]
        public void TheRecordHasNoStreetAddressAndNoOtherProfiles()
        {
            IReadOnlyDictionary<string, object> record = new BusinessRecord().BuildOrganization();

            Assert.False(record.ContainsKey("address"));
            Assert.False(record.ContainsKey("sameAs"));
        }

        [Fact]
        public void TheBusinessServesSurreyAndTheUnitedKingdom()
        {
            var areas = (Dictionary<string, object>[])new BusinessRecord().BuildOrganization()["areaServed"];

            Assert.Equal(new[] { "Surrey", "United Kingdom" }, areas.Select(x => (string)x["name"]));
            Assert.Equal(new[] { "AdministrativeArea", "Country" }, areas.Select(x => (string)x["@type"]));
        }

        // The site's record names the business by its "@id", so the two records are read as one
        // business and its site.
        [Fact]
        public void TheSitesPublisherIsTheBusiness()
        {
            var business = new BusinessRecord();

            IReadOnlyDictionary<string, object> site = business.BuildSite();

            Assert.Equal("@context", site.Keys.First());
            Assert.Equal("WebSite", site["@type"]);
            Assert.Equal(GlobalConstants.SystemName, site["name"]);
            Assert.Equal(GlobalConstants.ShortName, site["alternateName"]);
            Assert.Equal(GlobalConstants.SiteUrl + "/", site["url"]);
            var publisher = (Dictionary<string, object>)site["publisher"];
            Assert.Equal(business.BuildOrganization()["@id"], publisher["@id"]);
        }
    }
}
