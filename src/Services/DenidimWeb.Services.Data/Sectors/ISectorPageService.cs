namespace DenidimWeb.Services.Data.Sectors
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Sectors;

    public interface ISectorPageService
    {
        // The page of the kind of business whose address ends in this slug. Null when the kind
        // has no page (SectorPageRule), or no kind has the slug.
        Task<SectorPageViewModel> GetAsync(string slug);
    }
}
