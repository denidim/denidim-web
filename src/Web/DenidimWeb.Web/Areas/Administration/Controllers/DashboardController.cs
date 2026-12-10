namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Dashboard;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.Services.Counts;
    using DenidimWeb.Web.ViewModels.Administration;

    using Microsoft.AspNetCore.Mvc;

    // The panel's start page, at AdminAddresses.Start, where signing in lands: the figures of
    // what is waiting, each a link to its list, and the two tables of numbers.
    public class DashboardController : AdministrationController
    {
        private readonly IEnquiryAdminService enquiries;
        private readonly IReviewAdminService reviews;
        private readonly IDashboardService dashboard;

        public DashboardController(IEnquiryAdminService enquiries, IReviewAdminService reviews, IDashboardService dashboard)
        {
            this.enquiries = enquiries;
            this.reviews = reviews;
            this.dashboard = dashboard;
        }

        // Each table shows the last 30 days unless its word in the address asks for the days
        // since counting began (AdminAddresses.Dashboard).
        [HttpGet]
        public async Task<IActionResult> Index(
            [FromQuery(Name = AdminAddresses.VisitsPeriod)] string visits = null,
            [FromQuery(Name = AdminAddresses.HeardAboutPeriod)] string heardAbout = null)
        {
            var model = new DashboardViewModel
            {
                Enquiries = await this.enquiries.GetFiguresAsync(),
                Reviews = await this.reviews.GetFiguresAsync(),
                Visitors = await this.dashboard.GetVisitorsAsync(visits == AdminAddresses.SinceCountBegan),
                HeardAbout = await this.dashboard.GetHeardAboutAsync(heardAbout == AdminAddresses.SinceCountBegan),
                ThisBrowserIsCounted = SiteCounting.IsMarkedCounted(this.Request),
            };

            this.SetPageMeta("Dashboard", description: null, canonical: null);
            return this.View(model);
        }

        // The button under the table of what visitors did. A browser that has opened the panel
        // is left out of the count (AdministrationController); this puts it back, to try the
        // count out once signed out, and takes it out again.
        [HttpPost(AdminAddresses.CountThisBrowser)]
        public IActionResult CountThisBrowser()
        {
            SiteCounting.Mark(this.HttpContext, counted: true);
            return this.Redirect(AdminAddresses.Dashboard(false, false, AdminAddresses.VisitorsTable));
        }

        [HttpPost(AdminAddresses.DontCountThisBrowser)]
        public IActionResult DontCountThisBrowser()
        {
            SiteCounting.Mark(this.HttpContext, counted: false);
            return this.Redirect(AdminAddresses.Dashboard(false, false, AdminAddresses.VisitorsTable));
        }
    }
}
