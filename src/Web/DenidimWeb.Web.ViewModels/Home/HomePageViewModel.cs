namespace DenidimWeb.Web.ViewModels.Home
{
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels.Portfolio;
    using DenidimWeb.Web.ViewModels.Services;

    // Everything the home page shows that is not written in the page itself.
    public class HomePageViewModel
    {
        // The title and the description a search engine shows for the page. They name a price,
        // so they are put together from the data and not typed.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // Every example site that is shown, as a card, in the order the cards stand in.
        public IReadOnlyList<ExampleCardViewModel> Cards { get; set; }

        // How many cards there are, as the label beside the section's heading says it: each
        // card is a sheet of the drawing set.
        public string Sheets => this.Cards.Count == 1 ? "1 sheet" : this.Cards.Count + " sheets";

        // The services and their prices, as rows.
        public ServiceListViewModel Services { get; set; }

        // The prices the page's sentences name.
        public ServicePricesViewModel Prices { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }

        // The business and the site as a search engine reads them (BusinessRecord). The page
        // writes each as it is, and no visitor sees them.
        public IReadOnlyDictionary<string, object> BusinessRecord { get; set; }

        public IReadOnlyDictionary<string, object> SiteRecord { get; set; }
    }
}
