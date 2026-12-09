namespace DenidimWeb.Services.Data.Faq
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Faq;

    public interface IFaqPageService
    {
        Task<FaqPageViewModel> GetAsync();
    }
}
