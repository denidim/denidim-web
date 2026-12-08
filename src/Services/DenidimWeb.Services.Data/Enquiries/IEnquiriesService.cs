namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Enquiries;

    public interface IEnquiriesService
    {
        // Saves what the visitor sent through the contact form and gives back the new
        // enquiry's number.
        Task<int> CreateContactAsync(ContactInputModel input);

        // The same for the form that asks for a free homepage concept.
        Task<int> CreateConceptAsync(ConceptInputModel input);
    }
}
