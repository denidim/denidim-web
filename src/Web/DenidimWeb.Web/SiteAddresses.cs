namespace DenidimWeb.Web
{
    // The addresses of the pages kept in the database, each written once. A page's slug is in
    // its row; where the slug sits in the address is here, so every link to the page is built
    // the same way and an address cannot be spelt two ways in two views.
    public static class SiteAddresses
    {
        public const string Home = "/";

        // The list of all the services, and what the address of each service starts with.
        public const string Services = "/services";

        public static string Service(string slug)
        {
            return Services + "/" + slug;
        }
    }
}
