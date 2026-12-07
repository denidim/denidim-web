namespace DenidimWeb.Web.ViewModels.Portfolio
{
    // One row of what a site like an example costs: its service, or an add-on it shows with how
    // many times, and the price of that row as a page writes it.
    public class PriceRowViewModel
    {
        // "Website for a small firm", or "An extra page × 6".
        public string Name { get; set; }

        // The end of the address of the service's page. None for an add-on, which has no page.
        public string Slug { get; set; }

        public string Price { get; set; }
    }
}
