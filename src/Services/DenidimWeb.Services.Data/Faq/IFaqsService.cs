namespace DenidimWeb.Services.Data.Faq
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Faq;

    public interface IFaqsService
    {
        Task<IReadOnlyList<FaqGroupViewModel>> GetGroupsAsync();

        Task<IReadOnlyList<FaqItemViewModel>> GetForServiceAsync(string serviceSlug);
    }
}
