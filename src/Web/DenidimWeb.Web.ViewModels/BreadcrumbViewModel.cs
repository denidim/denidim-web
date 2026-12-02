namespace DenidimWeb.Web.ViewModels
{
    // One step of the breadcrumbs: the trail of links above a page that leads from the home
    // page down to the page itself.
    public class BreadcrumbViewModel
    {
        public string Name { get; set; }

        // Where the step leads. Null for the last step, the page the visitor is on: it is
        // named and is not a link.
        public string Address { get; set; }
    }
}
