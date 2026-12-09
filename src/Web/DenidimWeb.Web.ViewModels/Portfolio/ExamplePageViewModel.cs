namespace DenidimWeb.Web.ViewModels.Portfolio
{
    using System.Collections.Generic;

    // The page of one example site. Every text is ready, with its price written over its mark.
    // A list that is empty is left off the page with its heading.
    public class ExamplePageViewModel
    {
        // The title and the description a search engine shows for the page.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // The example as its card shows it: its name, its label and service, the address that
        // opens it, its two pictures, what to try first and the kinds it stands under.
        public ExampleCardViewModel Example { get; set; }

        // The small label above the main heading: "Example · Online shop".
        public string Tag { get; set; }

        public string Heading { get; set; }

        public string Lede { get; set; }

        // The sentence that says what a site like it costs, with the price in it.
        public string PriceNote { get; set; }

        // What the site does.
        public IReadOnlyList<PagePointViewModel> Does { get; set; }

        // What a customer's own site like it would have that the example does not. None for a
        // site built for a customer.
        public IReadOnlyList<PagePointViewModel> WhenYours { get; set; }

        // What a site like it costs, a row each: its service, then each add-on it shows.
        public IReadOnlyList<PriceRowViewModel> Costs { get; set; }

        // The place the business works in, when that place has a page of its own.
        public PageLinkViewModel Place { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }
    }
}
