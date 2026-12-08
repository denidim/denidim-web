namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Portfolio;
    using DenidimWeb.Web.ViewModels.Services;

    // Puts the model of the list of the example sites together from what the other services
    // know: the cards, the kinds of business that have a page, and the price the call names.
    public class WorkPageService : IWorkPageService
    {
        private readonly IPortfolioService portfolio;
        private readonly ISectorsService sectors;
        private readonly IServicesService services;

        public WorkPageService(IPortfolioService portfolio, ISectorsService sectors, IServicesService services)
        {
            this.portfolio = portfolio;
            this.sectors = sectors;
            this.services = services;
        }

        public async Task<WorkPageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();
            IReadOnlyList<ExampleCardViewModel> cards = await this.portfolio.GetCardsAsync();

            // The first card is on the first screen, on a phone too: its picture of the
            // computer is the largest thing there. Waiting to see if it is reached would only
            // make it late.
            if (cards.Count > 0)
            {
                cards[0].OnFirstScreen = true;
            }

            return new WorkPageViewModel
            {
                // The list is not a page kept in the database, so its title and its
                // description are written here. Neither names a price.
                MetaTitle = "Example Websites You Can Open and Try",
                MetaDescription = "Websites we built, from a six-page site for a salon to a booking system in daily use. Open each one and try it: tap in a price, book an hour, fill a basket.",
                Cards = cards,
                Sectors = await this.sectors.GetLinksAsync(),
                Call = new CallViewModel { Label = "Websites from " + prices.Website },
            };
        }
    }
}
