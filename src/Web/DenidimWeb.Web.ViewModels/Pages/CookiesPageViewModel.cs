namespace DenidimWeb.Web.ViewModels.Pages
{
    public class CookiesPageViewModel
    {
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // Whether this browser's visits are counted: the switch shows "Don't count my visits"
        // while they are, and "Count my visits again" once it was pressed.
        public bool VisitsAreCounted { get; set; }

        public CallViewModel Call { get; set; }
    }
}
