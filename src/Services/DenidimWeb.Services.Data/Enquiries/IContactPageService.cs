namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Enquiries;

    public interface IContactPageService
    {
        // Everything the contact page shows that is not written in the page itself: the form as
        // given, whether it was sent, and what stopped it, or null.
        Task<ContactPageViewModel> GetAsync(ContactInputModel form, bool sent, string problem);
    }
}
