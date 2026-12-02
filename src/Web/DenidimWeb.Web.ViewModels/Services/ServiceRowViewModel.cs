namespace DenidimWeb.Web.ViewModels.Services
{
    // One service as a list of services shows it: one row.
    public class ServiceRowViewModel
    {
        // Its place among the services that are shown, in two digits: "01". The line of one
        // service names another by this number ("Everything in 01, plus").
        public string Number { get; set; }

        public string Name { get; set; }

        // The end of the address of the service's own page.
        public string Slug { get; set; }

        // The line or two under the name: what the customer gets.
        public string Summary { get; set; }

        // The price as the page writes it: "from £750" or "£350".
        public string Price { get; set; }

        // What stands after the price of a service that is done every month ("a month").
        // Nothing for a service with a one-off price.
        public string PricePeriod { get; set; }
    }
}
