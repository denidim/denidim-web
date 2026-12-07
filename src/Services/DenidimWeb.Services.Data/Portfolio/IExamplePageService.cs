namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Portfolio;

    public interface IExamplePageService
    {
        // The page of the example whose address ends in this slug. Null when there is no such
        // page: no example has the slug, or it is hidden or deleted.
        Task<ExamplePageViewModel> GetAsync(string slug);
    }
}
