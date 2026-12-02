namespace DenidimWeb.Web.ViewModels
{
    // A link to a page kept in the database: the name the link shows and the slug its address
    // ends in.
    public class PageLinkViewModel
    {
        public string Name { get; set; }

        public string Slug { get; set; }
    }
}
