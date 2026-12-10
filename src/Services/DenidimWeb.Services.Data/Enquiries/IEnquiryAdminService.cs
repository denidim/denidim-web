namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Administration.Enquiries;

    // The enquiries as the admin panel reads them. Saving what a form sent is IEnquiriesService's
    // work; this one only reads what is saved.
    public interface IEnquiryAdminService
    {
        // Every enquiry, the newest first, each with its two marks.
        Task<EnquiryListViewModel> GetListAsync();

        // One enquiry with everything that was typed, or null when there is none with the number.
        Task<EnquiryPageViewModel> GetAsync(int id);
    }
}
