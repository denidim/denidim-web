namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.ViewModels.Administration.Enquiries;

    using Microsoft.AspNetCore.Mvc;

    // The enquiries the forms saved: the list, one with everything that was typed, and deleting
    // one for good. The public site has a controller of the same name, the one the forms are
    // sent to. Every action here therefore names its address from AdminAddresses and never
    // leads by an action's name, which could land on the public one.
    public class EnquiriesController : AdministrationController
    {
        // Carries the line "The enquiry has been deleted for good." across the redirect back to
        // the list.
        private const string NoticeKey = "EnquiriesNotice";

        private readonly IEnquiryAdminService enquiries;

        public EnquiriesController(IEnquiryAdminService enquiries)
        {
            this.enquiries = enquiries;
        }

        [HttpGet(AdminAddresses.Enquiries)]
        public async Task<IActionResult> Index()
        {
            EnquiryListViewModel model = await this.enquiries.GetListAsync();
            model.Notice = this.TempData[NoticeKey] as string;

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

        // The page that asks, and says what will be gone. Deleting is a form sent from it, so
        // no link and no script can delete an enquiry by itself.
        [HttpGet(AdminAddresses.DeleteEnquiryPattern)]
        public async Task<IActionResult> Delete(int id)
        {
            EnquiryPageViewModel model = await this.enquiries.GetAsync(id);
            if (model == null)
            {
                return this.NotFound();
            }

            this.SetPageMeta("Delete this enquiry", description: null, canonical: null);
            return this.View(model);
        }

        [HttpPost(AdminAddresses.DeleteEnquiryPattern)]
        public async Task<IActionResult> DeleteForGood(int id)
        {
            if (!await this.enquiries.DeleteAsync(id))
            {
                return this.NotFound();
            }

            this.TempData[NoticeKey] = EnquiryRules.DeletedMessage;
            return this.Redirect(AdminAddresses.Enquiries);
        }
    }
}
