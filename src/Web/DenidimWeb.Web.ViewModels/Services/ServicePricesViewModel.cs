namespace DenidimWeb.Web.ViewModels.Services
{
    // The prices a page names inside its sentences, each as the page writes it ("£750").
    //
    // They are worked out from the services' own prices. A sentence with the number typed into
    // it would go on saying the old price after the price was changed in the admin panel.
    public class ServicePricesViewModel
    {
        // "Business online": the Google profile, the email and the legal pages.
        public string BusinessOnline { get; set; }

        // The website for a small firm.
        public string Website { get; set; }

        // One of three equal parts of it: the website can be paid for in three.
        public string WebsiteInThree { get; set; }

        // The website with booking and quotes.
        public string WebsiteWithBooking { get; set; }

        // The online shop.
        public string OnlineShop { get; set; }

        // Where a custom system starts.
        public string CustomSystem { get; set; }

        // What a customer pays to move up from the website to the website with booking: the
        // difference between the two.
        public string MoveUpToBooking { get; set; }

        // The same for the online shop.
        public string MoveUpToShop { get; set; }

        // A month of support, at the level it starts from.
        public string Support { get; set; }

        // A month of local SEO.
        public string LocalSeo { get; set; }

        // A month of social media management.
        public string SocialMedia { get; set; }

        // The written description a custom system is sold by. Null when the service's row
        // holds no such price: the sentence that names it is then left off the page.
        public string Description { get; set; }

        // An hour of work outside the monthly support. Null when the service's row holds no
        // such price, as above.
        public string Hour { get; set; }
    }
}
