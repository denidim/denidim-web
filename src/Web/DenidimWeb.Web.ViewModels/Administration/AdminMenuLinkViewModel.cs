namespace DenidimWeb.Web.ViewModels.Administration
{
    // One place in the admin panel's menu: its name, its address, and whether the page on the
    // screen belongs to it.
    public class AdminMenuLinkViewModel
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public bool IsCurrent { get; set; }
    }
}
