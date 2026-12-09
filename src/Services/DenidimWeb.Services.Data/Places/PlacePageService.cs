namespace DenidimWeb.Services.Data.Places
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Places;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    // Puts the model of one place's page together: its texts with the price of the service
    // firms there usually start with, local examples, local reviews, services and kinds of
    // business.
    public class PlacePageService : IPlacePageService
    {
        private readonly IPortfolioService portfolio;
        private readonly IReviewsService reviews;
        private readonly ISectorsService sectors;
        private readonly IServicesService services;
        private readonly IDeletableEntityRepository<Place> places;

        public PlacePageService(
            IPortfolioService portfolio,
            IReviewsService reviews,
            ISectorsService sectors,
            IServicesService services,
            IDeletableEntityRepository<Place> places)
        {
            this.portfolio = portfolio;
            this.reviews = reviews;
            this.sectors = sectors;
            this.services = services;
            this.places = places;
        }

        public async Task<PlacePageViewModel> GetAsync(string slug)
        {
            Place place = await this.places
                .AllAsNoTracking()
                .Where(PlacePageRule.HasPage)
                .Include(x => x.StartService)
                .SingleOrDefaultAsync(x => x.Slug == slug);
            if (place == null)
            {
                return null;
            }

            var prices = new Dictionary<string, string>();
            if (place.StartService != null)
            {
                prices[PriceMarks.Price] = PriceText.Of(place.StartService.Price, place.StartService.IsPriceFrom);
            }

            ServiceListViewModel list = await this.services.GetListAsync();
            List<ServiceRowViewModel> shown = list.Built.Concat(list.Monthly).ToList();

            return new PlacePageViewModel
            {
                MetaTitle = PriceMarks.Fill(place.MetaTitle, prices),
                MetaDescription = PriceMarks.Fill(place.MetaDescription, prices),
                Slug = place.Slug,
                Name = place.Name,
                Heading = PriceMarks.Fill(place.Heading, prices),
                Lede = PriceMarks.Fill(place.Lede, prices),
                StartService = shown.FirstOrDefault(x => x.Slug == place.StartService?.Slug),
                LocalHeading = place.LocalHeading,
                LocalPoints = PageLines.Points(PriceMarks.Fill(place.LocalPoints, prices)),
                Cards = await this.portfolio.GetCardsForPlaceAsync(place.Slug),
                Reviews = await this.reviews.GetForPlaceAsync(place.Slug),
                Sectors = await this.sectors.GetLinksAsync(),
                Services = list.Built,
                Call = new CallViewModel { Label = "Web design in " + place.Name },
            };
        }
    }
}
