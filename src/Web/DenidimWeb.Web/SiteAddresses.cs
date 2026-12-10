namespace DenidimWeb.Web
{
    // The addresses that more than one place leads to, each written once. For a page kept in
    // the database, the slug is in its row; where the slug sits in the address is here, so every
    // link to the page is built the same way and an address cannot be spelt two ways in two
    // views.
    public static class SiteAddresses
    {
        public const string Home = "/";

        // Every price in one list. It is not a page kept in the database, but the menu, the
        // footer and other pages lead to it, so its address is written here once as well.
        public const string Pricing = "/pricing";

        // The list of all the services, and what the address of each service starts with.
        public const string Services = "/services";

        // What the address of the page of each kind of business starts with. There is no page
        // at this address itself: no page lists the kinds.
        public const string SectorsStart = "/websites-for";

        // The list of the example sites, and what the address of each one's own page starts
        // with.
        public const string Work = "/work";

        // Who builds the sites and how.
        public const string About = "/about";

        // Plain-English terms agreed in writing before work starts.
        public const string Terms = "/terms";

        // Every step of a website job, from the first message to the monthly support.
        public const string HowItWorks = "/how-it-works";

        // Questions people ask before they start.
        public const string Faq = "/faq";

        // Customer reviews, shown once at least one real review is visible.
        public const string Reviews = "/reviews";

        // What the address of each place's page starts with.
        public const string PlacesStart = "/web-design";

        // The form that asks for a free homepage concept. Every page's button leads to it, and
        // the call at the end of every page.
        public const string Concept = "/free-homepage-design";

        // The contact form, with the address and the phone number beside it.
        public const string Contact = "/contact";

        // What is done with what a visitor sends. The small print under each form leads to it.
        public const string Privacy = "/privacy";

        // Every cookie the site can set. The cookie notice and the footer lead to it.
        public const string Cookies = "/cookies";

        // The clause of /cookies with the switch that leaves a browser out of the count of
        // visits. /privacy leads to it, and the switch's two forms return to it.
        public const string CountSwitchId = "counting";

        public const string CountSwitch = Cookies + "#" + CountSwitchId;

        // Where the pages' script sends what a visitor did (CountController).
        public const string Count = "/count";

        // The switch's two forms: leave this browser out of the count, and count it again.
        public const string CountOff = Count + "/off";

        public const string CountOn = Count + "/on";

        public static string Service(string slug)
        {
            return Services + "/" + slug;
        }

        public static string Example(string slug)
        {
            return Work + "/" + slug;
        }

        public static string Sector(string slug)
        {
            return SectorsStart + "/" + slug;
        }

        public static string Place(string slug)
        {
            return PlacesStart + "/" + slug;
        }
    }
}
