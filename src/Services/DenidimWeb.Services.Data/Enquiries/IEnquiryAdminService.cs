namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Administration.Enquiries;

    // The enquiries in the admin panel. Saving what a form sent is IEnquiriesService's work; this
    // one reads what is saved, and deletes it.
    public interface IEnquiryAdminService
    {
        // Every enquiry, the newest first, each with its two marks.
        Task<EnquiryListViewModel> GetListAsync();

        // One enquiry with everything that was typed, or null when there is none with the number.
        Task<EnquiryPageViewModel> GetAsync(int id);

        // Takes the enquiry out of the table for good. False when there is none with the number.
        Task<bool> DeleteAsync(int id);

        // How many there are, and how many carry each mark, for the dashboard.
        Task<EnquiryFiguresViewModel> GetFiguresAsync();
    }
}
