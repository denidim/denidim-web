namespace DenidimWeb.Services.Data.Seo
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Seo;

    public interface ISitemapService
    {
        // The pages kept in the database that a search engine is asked to read: those that have
        // a page today, by the same rules that decide whether the page is shown.
        Task<SitemapViewModel> GetAsync();
    }
}
