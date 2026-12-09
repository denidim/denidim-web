namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Portfolio;

    public interface IPortfolioService
    {
        // Every example site that is shown, as a card, in the order the cards stand in.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsAsync();

        // The card of the example whose page's address ends in this slug. Null when there is
        // no such example, or it is hidden or deleted.
        Task<ExampleCardViewModel> GetCardAsync(string slug);

        // The cards of the examples shown under one kind of business, named by its slug.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForSectorAsync(string sectorSlug);

        // The cards of the examples that show one service, named by its slug.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForServiceAsync(string serviceSlug);

        // The cards of the examples built for firms in one place, named by its slug.
        Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForPlaceAsync(string placeSlug);
    }
}
