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

        public static string Service(string slug)
        {
            return Services + "/" + slug;
        }

        public static string Sector(string slug)
        {
            return SectorsStart + "/" + slug;
        }
    }
}
