namespace DenidimWeb.Web.ViewModels.Portfolio
{
    // One website as the portfolio shows it.
    public class PortfolioProjectViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Sector { get; set; }

        public string Summary { get; set; }

        public string Url { get; set; }

        public string DesktopImagePath { get; set; }

        public string MobileImagePath { get; set; }

        public bool IsConceptDemo { get; set; }
    }
}
