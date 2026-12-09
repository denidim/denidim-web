namespace DenidimWeb.Web
{
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Web.ViewModels.Seo;

    // The addresses the sitemap lists, in the order it lists them: the pages that are one of
    // their kind, then each page kept in the database, then the page of reviews while it is
    // open. Every address comes from SiteAddresses, so the sitemap spells it the way the links
    // do. A page that should not be found, an error page or the admin panel, is not here.
    public static class SitemapAddresses
    {
        private static readonly string[] OneOfTheirKind =
        {
            SiteAddresses.Home,
            SiteAddresses.Services,
            SiteAddresses.Pricing,
            SiteAddresses.Work,
            SiteAddresses.About,
            SiteAddresses.HowItWorks,
            SiteAddresses.Faq,
            SiteAddresses.Terms,
            SiteAddresses.Privacy,
            SiteAddresses.Cookies,
            SiteAddresses.Concept,
            SiteAddresses.Contact,
        };

        public static IReadOnlyList<string> Of(SitemapViewModel pages)
        {
            var addresses = new List<string>(OneOfTheirKind);

            addresses.AddRange(pages.Services.Select(SiteAddresses.Service));
            addresses.AddRange(pages.Sectors.Select(SiteAddresses.Sector));
            addresses.AddRange(pages.Examples.Select(SiteAddresses.Example));
            addresses.AddRange(pages.Places.Select(SiteAddresses.Place));

            if (pages.HasReviews)
            {
                addresses.Add(SiteAddresses.Reviews);
            }

            return addresses;
        }
    }
}
