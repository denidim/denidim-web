namespace DenidimWeb.Services.Data.Seo
{
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Seo;

    // The sitemap reads the same lists the footer and /work show. Whether a page is shown and
    // whether a search engine is told about it is then one rule in one place: a kind of
    // business that is hidden, or has lost its example, goes from both at once.
    public class SitemapService : ISitemapService
    {
        private readonly IServicesService services;
        private readonly ISectorsService sectors;
        private readonly IPortfolioService portfolio;
        private readonly IPlacesService places;
        private readonly IReviewsService reviews;

        public SitemapService(
            IServicesService services,
            ISectorsService sectors,
            IPortfolioService portfolio,
            IPlacesService places,
            IReviewsService reviews)
        {
            this.services = services;
            this.sectors = sectors;
            this.portfolio = portfolio;
            this.places = places;
            this.reviews = reviews;
        }

        // No failure is caught here, unlike in the footer. A visitor has to get a page even when
        // the database cannot be read; a search engine that gets an error asks again later,
        // which is better than handing it a list with pages missing.
        public async Task<SitemapViewModel> GetAsync()
        {
            return new SitemapViewModel
            {
                Services = (await this.services.GetLinksAsync()).Select(x => x.Slug).ToList(),
                Sectors = (await this.sectors.GetLinksAsync()).Select(x => x.Slug).ToList(),
                Examples = (await this.portfolio.GetCardsAsync()).Select(x => x.Slug).ToList(),
                Places = (await this.places.GetLinksAsync()).Select(x => x.Slug).ToList(),
                HasReviews = await this.reviews.HasAnyAsync(),
            };
        }
    }
}
