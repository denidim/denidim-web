namespace DenidimWeb.Web.ViewModels.Services
{
    // Everything the list of all the services shows that is not written in the page itself.
    public class AllServicesPageViewModel
    {
        // The title and the description a search engine shows for the page. The description
        // names a price, so it is put together from the data and not typed.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // The services and their prices, as rows.
        public ServiceListViewModel Services { get; set; }

        // The prices the page's sentences name.
        public ServicePricesViewModel Prices { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }
    }
}
