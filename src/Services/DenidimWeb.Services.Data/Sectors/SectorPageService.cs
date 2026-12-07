namespace DenidimWeb.Services.Data.Sectors
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Sectors;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    // Puts the model of one kind of business's page together: the texts of its row with the
    // price of the service it starts with written over the mark, the cards of its examples as
    // every list shows them, and the services that suit it as the rows of the list of services.
    public class SectorPageService : ISectorPageService
    {
        private readonly IPortfolioService portfolio;
        private readonly IServicesService services;
        private readonly IDeletableEntityRepository<Sector> sectors;

        public SectorPageService(
            IPortfolioService portfolio,
            IServicesService services,
            IDeletableEntityRepository<Sector> sectors)
        {
            this.portfolio = portfolio;
            this.services = services;
            this.sectors = sectors;
        }

        public async Task<SectorPageViewModel> GetAsync(string slug)
        {
            // Only a kind that has a page is read: one with no example to show answers "not
            // found" (SectorPageRule).
            Sector sector = await this.sectors
                .AllAsNoTracking()
                .Where(SectorPageRule.HasPage)
                .Include(x => x.StartService)
                .Include(x => x.Services)
                .AsSplitQuery()
                .SingleOrDefaultAsync(x => x.Slug == slug);
            if (sector == null)
            {
                return null;
            }

            // The one price a text of a kind names is the price of the service it starts with,
            // read whether or not that service is shown: a sentence cannot leave its price out.
            // With no such service there is none, and the mark stays as it is (PriceMarks).
            var prices = new Dictionary<string, string>();
            if (sector.StartService != null)
            {
                prices[PriceMarks.Price] = PriceText.Of(sector.StartService.Price, sector.StartService.IsPriceFrom);
            }

            // The services as every list shows them. The rows of this kind's, with their numbers
            // and prices, are taken from here and not worked out a second time; one that is
            // hidden is not in the list and is left off.
            ServiceListViewModel list = await this.services.GetListAsync();
            List<ServiceRowViewModel> shown = list.Built.Concat(list.Monthly).ToList();
            HashSet<string> suits = sector.Services.Select(x => x.Slug).ToHashSet();

            ServicePricesViewModel listPrices = await this.services.GetPricesAsync();

            return new SectorPageViewModel
            {
                MetaTitle = PriceMarks.Fill(sector.MetaTitle, prices),
                MetaDescription = PriceMarks.Fill(sector.MetaDescription, prices),
                Slug = sector.Slug,
                Name = sector.Name,
                Heading = PriceMarks.Fill(sector.Heading, prices),
                Lede = PriceMarks.Fill(sector.Lede, prices),
                StartService = shown.FirstOrDefault(x => x.Slug == sector.StartService?.Slug),
                NeedsHeading = sector.NeedsHeading,
                Needs = PageLines.Points(PriceMarks.Fill(sector.Needs, prices)),
                Cards = await this.portfolio.GetCardsForSectorAsync(sector.Slug),
                Services = shown.Where(x => suits.Contains(x.Slug)).ToList(),
                Call = new CallViewModel { Label = "Websites from " + listPrices.Website },
            };
        }
    }
}
