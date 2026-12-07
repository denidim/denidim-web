namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Portfolio;

    public interface IPortfolioService
    {
        // Every example site that is shown, as a card, in the order the cards stand in.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsAsync();

        // The cards of the examples shown under one kind of business, named by its slug.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForSectorAsync(string sectorSlug);

        // The cards of the examples that show one service, named by its slug.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForServiceAsync(string serviceSlug);

        // The kinds of business that have at least one project to show, in their own order.
        Task<IReadOnlyList<PageLinkViewModel>> GetSectorsAsync();
    }
}
