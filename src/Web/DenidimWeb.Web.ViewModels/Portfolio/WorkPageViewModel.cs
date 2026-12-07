namespace DenidimWeb.Web.ViewModels.Portfolio
{
    using System.Collections.Generic;

    // Everything the list of the example sites shows that is not written in the page itself.
    public class WorkPageViewModel
    {
        // The title and the description a search engine shows for the page.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // Every example site that is shown, as a card, in the order the cards stand in.
        public IReadOnlyList<ExampleCardViewModel> Cards { get; set; }

        // The kinds of business that have a page, each a link to it.
        public IReadOnlyList<PageLinkViewModel> Sectors { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }
    }
}
