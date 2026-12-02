namespace DenidimWeb.Web.ViewModels
{
    using System.Collections.Generic;

    // What the foot of every page shows that comes from the database.
    public class FooterViewModel
    {
        // The services that are shown, in the order they are sold in.
        public IReadOnlyList<PageLinkViewModel> Services { get; set; }
    }
}
