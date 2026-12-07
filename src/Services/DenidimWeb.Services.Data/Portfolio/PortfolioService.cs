namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Microsoft.EntityFrameworkCore;

    public class PortfolioService : IPortfolioService
    {
        // The label of a site built for a customer and in use.
        public const string LiveLabel = "Live · in daily use";

        // The label of a site invented to show what a site could be. The demo sites call
        // themselves the same.
        public const string ExampleLabel = "Example";

        // The words a card puts before the price.
        public const string PriceLineStart = "A site like this: ";

        private readonly IDeletableEntityRepository<PortfolioProject> projects;
        private readonly IDeletableEntityRepository<Sector> sectors;

        public PortfolioService(
            IDeletableEntityRepository<PortfolioProject> projects,
            IDeletableEntityRepository<Sector> sectors)
        {
            this.projects = projects;
            this.sectors = sectors;
        }

        public Task<IReadOnlyList<ExampleCardViewModel>> GetCardsAsync()
        {
            return this.CardsAsync(this.Visible());
        }

        public Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForSectorAsync(string sectorSlug)
        {
            string wanted = sectorSlug?.Trim();

            return this.CardsAsync(this.Visible().Where(x => x.Sectors.Any(sector => sector.Slug == wanted)));
        }

        public Task<IReadOnlyList<ExampleCardViewModel>> GetCardsForServiceAsync(string serviceSlug)
        {
            string wanted = serviceSlug?.Trim();

            return this.CardsAsync(this.Visible().Where(x => x.Services.Any(service => service.Slug == wanted)));
        }

        public async Task<IReadOnlyList<PageLinkViewModel>> GetSectorsAsync()
        {
            return await this.sectors
                .AllAsNoTracking()
                .Where(x => x.IsVisible && x.PortfolioProjects.Any(project => project.IsVisible))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .Select(x => new PageLinkViewModel
                {
                    Name = x.Name,
                    Slug = x.Slug,
                })
                .ToListAsync();
        }

        // The service an example is priced by: of the services it shows that are built and
        // shown, the dearest. Most examples show one. A monthly service is never the price of a
        // site. None when no service fits.
        internal static Service PricedBy(PortfolioProject project)
        {
            return project.Services
                .Where(x => x.IsVisible && x.Group == ServiceGroup.Built)
                .OrderByDescending(x => x.Price)
                .FirstOrDefault();
        }

        // What a site like the example costs: the price of its service, and each add-on it
        // shows times the number of times it shows it. It is "from" when the service's price
        // is, or any add-on's. Written in this one place, so the card and the example's own
        // page cannot disagree, and both follow a price changed in the admin panel.
        internal static string PriceOf(Service service, IEnumerable<PortfolioProjectAddOn> addOns)
        {
            if (service == null)
            {
                return null;
            }

            List<PortfolioProjectAddOn> shown = addOns.ToList();
            decimal amount = service.Price + shown.Sum(x => x.AddOn.Price * x.Count);
            bool isFrom = service.IsPriceFrom || shown.Any(x => x.AddOn.IsPriceFrom);

            return PriceText.Of(amount, isFrom);
        }

        // The view model is filled in by hand, one line per value, so what the page gets is
        // written here. A value that is renamed or removed stops the build, where a mapping
        // library would let it arrive empty.
        private static ExampleCardViewModel Card(PortfolioProject project, ISet<string> sectorsWithPage)
        {
            Service service = PricedBy(project);
            string price = PriceOf(service, project.AddOns);

            return new ExampleCardViewModel
            {
                Slug = project.Slug,
                Name = project.Name,
                Summary = project.Summary,
                TryThis = project.TryThis,
                Url = project.Url,
                IsExample = project.IsExample,
                Label = project.IsExample ? ExampleLabel : LiveLabel,
                Service = service == null ? null : new PageLinkViewModel { Name = service.Name, Slug = service.Slug },
                Price = price,
                PriceLine = project.IsExample && price != null ? PriceLineStart + price : null,
                DesktopImagePath = project.DesktopImagePath,
                MobileImagePath = project.MobileImagePath,
                Sectors = project.Sectors
                    .Where(x => sectorsWithPage.Contains(x.Slug))
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Name)
                    .Select(x => new PageLinkViewModel { Name = x.Name, Slug = x.Slug })
                    .ToList(),
            };
        }

        private IQueryable<PortfolioProject> Visible()
        {
            return this.projects.AllAsNoTracking().Where(x => x.IsVisible);
        }

        // The examples are read whole, with their services, add-ons and kinds: the price and
        // the labels are worked out here and not by the database, and there are only a few.
        private async Task<IReadOnlyList<ExampleCardViewModel>> CardsAsync(IQueryable<PortfolioProject> query)
        {
            List<PortfolioProject> shown = await query
                .Include(x => x.Services)
                .Include(x => x.Sectors)
                .Include(x => x.AddOns).ThenInclude(x => x.AddOn)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .AsSplitQuery()
                .ToListAsync();

            if (shown.Count == 0)
            {
                return new List<ExampleCardViewModel>();
            }

            HashSet<string> withPage = (await this.sectors
                .AllAsNoTracking()
                .Where(SectorPageRule.HasPage)
                .Select(x => x.Slug)
                .ToListAsync())
                .ToHashSet();

            return shown.Select(x => Card(x, withPage)).ToList();
        }
    }
}
