namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.ViewModels.Administration.Enquiries;

    using Microsoft.AspNetCore.Mvc;

    // The enquiries the forms saved: the list, and one with everything that was typed. The
    // public site has a controller of the same name, the one the forms are sent to. Every
    // action here therefore names its address from AdminAddresses and never leads by an
    // action's name, which could land on the public one.
    public class EnquiriesController : AdministrationController
    {
        private readonly IEnquiryAdminService enquiries;

        public EnquiriesController(IEnquiryAdminService enquiries)
        {
            this.enquiries = enquiries;
        }

        [HttpGet(AdminAddresses.Enquiries)]
        public async Task<IActionResult> Index()
        {
            EnquiryListViewModel model = await this.enquiries.GetListAsync();

            this.SetPageMeta("Enquiries", description: null, canonical: null);
            return this.View(model);
        }

        [HttpGet(AdminAddresses.EnquiryPattern)]
        public async Task<IActionResult> Details(int id)
        {
            EnquiryPageViewModel model = await this.enquiries.GetAsync(id);
            if (model == null)
            {
                return this.NotFound();
            }

            this.SetPageMeta("Enquiry", description: null, canonical: null);
            return this.View(model);
        }
    }
}
