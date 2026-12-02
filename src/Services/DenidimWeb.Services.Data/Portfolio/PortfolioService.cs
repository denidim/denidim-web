namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Microsoft.EntityFrameworkCore;

    public class PortfolioService : IPortfolioService
    {
        private readonly IDeletableEntityRepository<PortfolioProject> projects;
        private readonly IDeletableEntityRepository<Sector> sectors;

        public PortfolioService(
            IDeletableEntityRepository<PortfolioProject> projects,
            IDeletableEntityRepository<Sector> sectors)
        {
            this.projects = projects;
            this.sectors = sectors;
        }

        public async Task<IReadOnlyList<PortfolioProjectViewModel>> GetVisibleAsync(string sectorSlug = null)
        {
            IQueryable<PortfolioProject> query = this.projects.AllAsNoTracking().Where(x => x.IsVisible);

            if (!string.IsNullOrWhiteSpace(sectorSlug))
            {
                var wanted = sectorSlug.Trim();
                query = query.Where(x => x.Sectors.Any(sector => sector.Slug == wanted));
            }

            // The view model is filled in by hand, one line per value, so what the page gets is
            // written here. A value that is renamed or removed stops the build, where a mapping
            // library would let it arrive empty.
            return await query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .Select(x => new PortfolioProjectViewModel
                {
                    Id = x.Id,
                    Slug = x.Slug,
                    Name = x.Name,
                    Summary = x.Summary,
                    Url = x.Url,
                    DesktopImagePath = x.DesktopImagePath,
                    MobileImagePath = x.MobileImagePath,
                    IsConceptDemo = x.IsConceptDemo,
                })
                .ToListAsync();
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
    }
}
