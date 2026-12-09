namespace DenidimWeb.Services.Data.Places
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;

    public interface IPlacesService
    {
        Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync();
    }
}
