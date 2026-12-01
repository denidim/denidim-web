namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Enquiries;

    public interface IEnquiriesService
    {
        // Saves what the visitor sent and gives back the new enquiry's number.
        Task<int> CreateAsync(EnquiryInputModel input, EnquiryKind kind);
    }
}
