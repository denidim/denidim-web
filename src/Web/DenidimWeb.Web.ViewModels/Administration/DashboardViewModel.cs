namespace DenidimWeb.Web.ViewModels.Administration
{
    using DenidimWeb.Web.ViewModels.Administration.Dashboard;
    using DenidimWeb.Web.ViewModels.Administration.Enquiries;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    // The admin panel's start page.
    public class DashboardViewModel
    {
        public EnquiryFiguresViewModel Enquiries { get; set; }

        public ReviewFiguresViewModel Reviews { get; set; }

        // What visitors did on the site. Each of the two tables has a period of its own.
        public VisitorCountsViewModel Visitors { get; set; }

        // How the people who sent an enquiry heard about us.
        public CountTableViewModel HeardAbout { get; set; }

        // Whether this browser's looks at the public site are counted once it is signed out. A
        // browser that has opened the panel is not, unless the button under the first table
        // put it back.
        public bool ThisBrowserIsCounted { get; set; }
    }
}
