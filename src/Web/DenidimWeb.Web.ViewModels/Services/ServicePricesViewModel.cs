namespace DenidimWeb.Web.ViewModels.Services
{
    // The prices a page names inside its sentences, each as the page writes it ("£750").
    //
    // They are worked out from the services' own prices. A sentence with the number typed into
    // it would go on saying the old price after the price was changed in the admin panel.
    public class ServicePricesViewModel
    {
        // The website for a small firm.
        public string Website { get; set; }

        // One of three equal parts of it: the website can be paid for in three.
        public string WebsiteInThree { get; set; }

        // The website with booking and quotes.
        public string WebsiteWithBooking { get; set; }

        // What a customer pays to move up from the website to the website with booking: the
        // difference between the two.
        public string MoveUpToBooking { get; set; }

        // A month of support, at the level it starts from.
        public string Support { get; set; }
    }
}
