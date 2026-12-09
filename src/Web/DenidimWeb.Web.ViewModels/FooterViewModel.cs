namespace DenidimWeb.Web.ViewModels
{
    using System.Collections.Generic;

    // What the foot of every page shows that comes from the database.
    public class FooterViewModel
    {
        // The services that are shown, in the order they are sold in.
        public IReadOnlyList<PageLinkViewModel> Services { get; set; }

        // The kinds of business that have a page, in their own order.
        public IReadOnlyList<PageLinkViewModel> Sectors { get; set; }

        // The places that have a page, in their own order.
        public IReadOnlyList<PageLinkViewModel> Places { get; set; }

        // True when at least one visible review exists and /reviews has a page.
        public bool HasReviews { get; set; }
    }
}
