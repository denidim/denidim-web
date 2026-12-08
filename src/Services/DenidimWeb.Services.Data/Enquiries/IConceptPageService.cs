namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Enquiries;

    public interface IConceptPageService
    {
        // Everything the page of the free homepage concept shows that is not written in the
        // page itself: the price of a website, the form as given, whether it was sent, and what
        // stopped it, or null.
        Task<ConceptPageViewModel> GetAsync(ConceptInputModel form, bool sent, string problem);
    }
}
