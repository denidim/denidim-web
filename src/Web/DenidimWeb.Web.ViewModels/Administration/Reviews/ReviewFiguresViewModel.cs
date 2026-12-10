namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    // The reviews' two figures on the dashboard: how many the site shows, and how many are
    // hidden. Neither asks for anything to be done, so neither stands out.
    public class ReviewFiguresViewModel
    {
        public int Shown { get; set; }

        public int Hidden { get; set; }
    }
}
