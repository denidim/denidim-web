namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Enquiries;

    public interface IEnquiriesService
    {
        // Saves what the visitor sent through the contact form, tells the business and the
        // visitor by email, and gives back the enquiry's number. The same enquiry sent again
        // within ten minutes is not saved or emailed again: its number is the first one's.
        Task<int> CreateContactAsync(ContactInputModel input);

        // The same for the form that asks for a free homepage concept.
        Task<int> CreateConceptAsync(ConceptInputModel input);
    }
}
