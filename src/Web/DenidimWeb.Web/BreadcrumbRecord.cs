namespace DenidimWeb.Web
{
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Common;
    using DenidimWeb.Web.ViewModels;

    // The breadcrumbs as a search engine reads them: a BreadcrumbList record made from the trail
    // the page shows (_Breadcrumbs.cshtml), so the record and the trail cannot differ. Google
    // can show the trail in place of the address in a search result.
    public static class BreadcrumbRecord
    {
        // "@context" says how the rest is read, so it comes first.
        public static IReadOnlyDictionary<string, object> Build(IReadOnlyList<BreadcrumbViewModel> trail)
        {
            return new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = trail.Select((crumb, index) => Item(crumb, index + 1)).ToArray(),
            };
        }

        // A step by its place in the trail, counted from 1. Its address is written whole, on
        // the live site's, as a record asks. The last step is the page itself: it has no
        // address on the page, and Google allows the record to leave it off too.
        private static Dictionary<string, object> Item(BreadcrumbViewModel crumb, int position)
        {
            var item = new Dictionary<string, object>
            {
                ["@type"] = "ListItem",
                ["position"] = position,
                ["name"] = crumb.Name,
            };

            if (crumb.Address != null)
            {
                item["item"] = GlobalConstants.SiteUrl + crumb.Address;
            }

            return item;
        }
    }
}
