namespace DenidimWeb.Web.ViewModels.Sectors
{
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels.Portfolio;
    using DenidimWeb.Web.ViewModels.Services;

    // The page of one kind of business. Every text is ready, with the price of the service the
    // kind starts with written over its mark. A list that is empty is left off the page with its
    // heading.
    public class SectorPageViewModel
    {
        // The title and the description a search engine shows for the page.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // The slug the page's address ends in, and the name its breadcrumbs carry.
        public string Slug { get; set; }

        public string Name { get; set; }

        public string Heading { get; set; }

        public string Lede { get; set; }

        // The service the kind starts with, as the list of services shows it: the head names it
        // with its price. None when it is not shown, and the head leaves the line off.
        public ServiceRowViewModel StartService { get; set; }

        // What a site for this kind of business has to do, under its own heading.
        public string NeedsHeading { get; set; }

        public IReadOnlyList<PagePointViewModel> Needs { get; set; }

        // The example sites shown under it, as cards, in the order the cards stand in.
        public IReadOnlyList<ExampleCardViewModel> Cards { get; set; }

        // The services that suit it, as the rows of the list of services, in their own order.
        public IReadOnlyList<ServiceRowViewModel> Services { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }
    }
}
