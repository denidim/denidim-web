namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Administration;

    using Microsoft.AspNetCore.Mvc;

    // The panel's start page, at AdminAddresses.Start, where signing in lands: the figures of
    // what is waiting, each a link to its list.
    public class DashboardController : AdministrationController
    {
        private readonly IEnquiryAdminService enquiries;
        private readonly IReviewAdminService reviews;

        public DashboardController(IEnquiryAdminService enquiries, IReviewAdminService reviews)
        {
            this.enquiries = enquiries;
            this.reviews = reviews;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                Enquiries = await this.enquiries.GetFiguresAsync(),
                Reviews = await this.reviews.GetFiguresAsync(),
            };

            this.SetPageMeta("Dashboard", description: null, canonical: null);
            return this.View(model);
        }
    }
}
