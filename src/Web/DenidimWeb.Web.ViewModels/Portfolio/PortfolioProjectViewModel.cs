namespace DenidimWeb.Web.ViewModels.Portfolio
{
    // One website as the portfolio shows it.
    public class PortfolioProjectViewModel
    {
        public int Id { get; set; }

        // The end of the address of the site's own page.
        public string Slug { get; set; }

        public string Name { get; set; }

        public string Summary { get; set; }

        public string Url { get; set; }

        public string DesktopImagePath { get; set; }

        public string MobileImagePath { get; set; }

        public bool IsConceptDemo { get; set; }
    }
}
