namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Portfolio;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    // Puts the model of one example's page together: its card, as every list shows it, and
    // around it the texts of its page with the price written over its mark, and the rows of
    // what a site like it costs.
    public class ExamplePageService : IExamplePageService
    {
        private readonly IPortfolioService portfolio;
        private readonly IServicesService services;
        private readonly IDeletableEntityRepository<PortfolioProject> projects;

        public ExamplePageService(
            IPortfolioService portfolio,
            IServicesService services,
            IDeletableEntityRepository<PortfolioProject> projects)
        {
            this.portfolio = portfolio;
            this.services = services;
            this.projects = projects;
        }

        public async Task<ExamplePageViewModel> GetAsync(string slug)
        {
            // The card comes from the one place that makes cards, so the page and its card on
            // the list cannot disagree on the price, the label or the kinds.
            ExampleCardViewModel card = await this.portfolio.GetCardAsync(slug);
            if (card == null)
            {
                return null;
            }

            // The texts of the page, and what the rows of the price are made of. The row is
            // read again by its slug; one hidden between the two reads has no page.
            PortfolioProject project = await this.projects
                .AllAsNoTracking()
                .Include(x => x.Services)
                .Include(x => x.AddOns).ThenInclude(x => x.AddOn)
                .AsSplitQuery()
                .SingleOrDefaultAsync(x => x.Slug == card.Slug && x.IsVisible);
            if (project == null)
            {
                return null;
            }

            // The one price a text of an example names is what a site like it costs. With no
            // service to be priced by there is none, and the mark stays as it is (PriceMarks).
            var prices = new Dictionary<string, string>();
            if (card.Price != null)
            {
                prices[PriceMarks.Price] = card.Price;
            }

            ServicePricesViewModel listPrices = await this.services.GetPricesAsync();

            return new ExamplePageViewModel
            {
                MetaTitle = PriceMarks.Fill(project.MetaTitle, prices),
                MetaDescription = PriceMarks.Fill(project.MetaDescription, prices),
                Example = card,
                Tag = card.Service == null ? card.Label : card.Label + " · " + card.Service.Name,
                Heading = PriceMarks.Fill(project.Heading, prices),
                Lede = PriceMarks.Fill(project.Lede, prices),
                PriceNote = PriceMarks.Fill(project.PriceNote, prices),
                Does = PointsOf(PriceMarks.Fill(project.Does, prices)),
                WhenYours = PointsOf(PriceMarks.Fill(project.WhenYours, prices)),
                Costs = CostsOf(project),
                Call = new CallViewModel { Label = "Websites from " + listPrices.Website },
            };
        }

        // "title | text", a point to a line.
        private static List<PagePointViewModel> PointsOf(string text)
        {
            return PageLines.Of(text)
                .Select(PageLines.Parts)
                .Select(parts => new PagePointViewModel
                {
                    Title = PageLines.Part(parts, 0),
                    Text = PageLines.Part(parts, 1),
                })
                .ToList();
        }

        // The service the example is priced by, then each add-on it shows, with the price of
        // each row. They are the parts of the sum on its card (PortfolioService.PriceOf).
        private static List<PriceRowViewModel> CostsOf(PortfolioProject project)
        {
            var rows = new List<PriceRowViewModel>();

            Service service = PortfolioService.PricedBy(project);
            if (service == null)
            {
                return rows;
            }

            rows.Add(new PriceRowViewModel
            {
                Name = service.Name,
                Slug = service.Slug,
                Price = PriceText.Of(service.Price, service.IsPriceFrom),
            });

            rows.AddRange(project.AddOns
                .OrderBy(x => x.AddOn.DisplayOrder)
                .ThenBy(x => x.AddOn.Name)
                .Select(x => new PriceRowViewModel
                {
                    Name = x.Count == 1 ? x.AddOn.Name : x.AddOn.Name + " × " + x.Count.ToString(CultureInfo.InvariantCulture),
                    Price = PriceText.Of(x.AddOn.Price * x.Count, x.AddOn.IsPriceFrom),
                }));

            return rows;
        }
    }
}
