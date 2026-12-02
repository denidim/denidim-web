namespace DenidimWeb.Web.ViewModels.Services
{
    // Something a customer can add to a service: what it is and its price as a page writes it,
    // "from £600" or "£60 for each 20".
    public class AddOnViewModel
    {
        public string Name { get; set; }

        public string Price { get; set; }

        // The services it can be added to, by their names, as the list of prices writes them:
        // "Website with booking and quotes, Online shop". Null on the page of a service, which
        // lists only its own add-ons.
        public string GoesWith { get; set; }
    }
}
