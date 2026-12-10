namespace DenidimWeb.Web.ViewModels.Administration
{
    using DenidimWeb.Web.ViewModels.Administration.Enquiries;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    // The admin panel's start page.
    public class DashboardViewModel
    {
        public EnquiryFiguresViewModel Enquiries { get; set; }

        public ReviewFiguresViewModel Reviews { get; set; }
    }
}
