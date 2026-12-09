namespace DenidimWeb.Web.ViewModels.Seo
{
    using System.Collections.Generic;

    // The pages kept in the database that have a page today, each by the slug its address ends
    // in, and whether the page of reviews is open. The pages that are one of their kind are not
    // here: their addresses are in the code.
    public class SitemapViewModel
    {
        public IReadOnlyList<string> Services { get; set; }

        public IReadOnlyList<string> Sectors { get; set; }

        public IReadOnlyList<string> Examples { get; set; }

        public IReadOnlyList<string> Places { get; set; }

        public bool HasReviews { get; set; }
    }
}
