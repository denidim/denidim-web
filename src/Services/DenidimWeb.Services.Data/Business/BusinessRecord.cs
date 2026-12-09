namespace DenidimWeb.Services.Data.Business
{
    using System.Collections.Generic;

    using DenidimWeb.Common;

    // The business and the site as a search engine reads them: two records the home page writes
    // for Google, and no visitor sees. The name, the address and the contact details come from
    // GlobalConstants, as the footer's do, so the record and the pages cannot say two things.
    public class BusinessRecord : IBusinessRecord
    {
        // The record's own words. No page shows them.
        private const string Description = "Websites, online shops and booking systems for UK businesses, built by one developer in Surrey. Fixed prices, pay once and own it.";

        // The logo has to be a file a search engine can fetch: the mark in the header is drawn
        // with CSS.
        private const string LogoPath = "/icon-512.png";

        // How the site's record names the business without writing it out again.
        private const string BusinessId = GlobalConstants.SiteUrl + "/#business";

        // An Organization and not a LocalBusiness: a LocalBusiness asks for a street address,
        // and a business run from home shows none. No "sameAs" either until the business has a
        // profile elsewhere to name. "@context" is put first so it reads first in the record.
        public IReadOnlyDictionary<string, object> BuildOrganization()
        {
            return new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "Organization",
                ["@id"] = BusinessId,
                ["name"] = GlobalConstants.SystemName,
                ["alternateName"] = GlobalConstants.ShortName,
                ["url"] = GlobalConstants.SiteUrl + "/",
                ["logo"] = GlobalConstants.SiteUrl + LogoPath,
                ["description"] = Description,
                ["email"] = GlobalConstants.ContactEmail,
                ["telephone"] = GlobalConstants.ContactPhoneNumber,
                ["areaServed"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "AdministrativeArea", ["name"] = "Surrey" },
                    new Dictionary<string, object> { ["@type"] = "Country", ["name"] = "United Kingdom" },
                },
            };
        }

        // Google reads the site's name from this record and shows it above every result, the
        // short name where the full one has no room. The publisher is the business, by its "@id".
        public IReadOnlyDictionary<string, object> BuildSite()
        {
            return new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebSite",
                ["@id"] = GlobalConstants.SiteUrl + "/#website",
                ["name"] = GlobalConstants.SystemName,
                ["alternateName"] = GlobalConstants.ShortName,
                ["url"] = GlobalConstants.SiteUrl + "/",
                ["publisher"] = new Dictionary<string, object> { ["@id"] = BusinessId },
            };
        }
    }
}
