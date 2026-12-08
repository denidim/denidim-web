namespace DenidimWeb.Web.ViewModels.Portfolio
{
    using System.Collections.Generic;

    // One example site as a card shows it, wherever the card stands: on the list of examples,
    // the home page, the page of a kind of business and the page of a service. Everything on
    // it is ready: the label, the price and the kinds it links to.
    public class ExampleCardViewModel
    {
        // The end of the address of the example's own page.
        public string Slug { get; set; }

        public string Name { get; set; }

        // The line on the card: what the site is.
        public string Summary { get; set; }

        // What to try first once the site is open. None for a site in daily use.
        public string TryThis { get; set; }

        // The address the site itself answers at.
        public string Url { get; set; }

        // A site invented to show what a site could be, not one built for a customer.
        public bool IsExample { get; set; }

        // "Live · in daily use" or "Example".
        public string Label { get; set; }

        // The service the site shows, the one its price is worked out from. None when it shows
        // no service that is built and shown.
        public PageLinkViewModel Service { get; set; }

        // What a site like it costs, written as a page writes a price: "from £1,290". None
        // when it has no service to be priced by.
        public string Price { get; set; }

        // The price as the card says it: "A site like this: from £1,290". None on a site in
        // daily use, whose price is a sentence of its own page.
        public string PriceLine { get; set; }

        // The large file of each picture, as a path under wwwroot.
        public string DesktopImagePath { get; set; }

        public string MobileImagePath { get; set; }

        // The card stands on the first screen of its page, so its pictures load at once and
        // not when they are reached. Only the page that puts it there knows.
        public bool OnFirstScreen { get; set; }

        // The kinds of business it stands under that have a page, in their own order.
        public IReadOnlyList<PageLinkViewModel> Sectors { get; set; }
    }
}
