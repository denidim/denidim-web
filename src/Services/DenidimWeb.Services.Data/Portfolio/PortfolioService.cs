namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Microsoft.EntityFrameworkCore;

    public class PortfolioService : IPortfolioService
    {
        private readonly IDeletableEntityRepository<PortfolioProject> projects;

        public PortfolioService(IDeletableEntityRepository<PortfolioProject> projects)
        {
            this.projects = projects;
        }

        public async Task<IReadOnlyList<PortfolioProjectViewModel>> GetVisibleAsync(string sector = null)
        {
            IQueryable<PortfolioProject> query = this.projects.AllAsNoTracking().Where(x => x.IsVisible);

            if (!string.IsNullOrWhiteSpace(sector))
            {
                var wanted = sector.Trim();
                query = query.Where(x => x.Sector == wanted);
            }

            // The view model is filled in by hand, one line per value, so what the page gets is
            // written here. A value that is renamed or removed stops the build, where a mapping
            // library would let it arrive empty.
            return await query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Title)
                .Select(x => new PortfolioProjectViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Sector = x.Sector,
                    Summary = x.Summary,
                    Url = x.Url,
                    DesktopImagePath = x.DesktopImagePath,
                    MobileImagePath = x.MobileImagePath,
                    IsConceptDemo = x.IsConceptDemo,
                })
                .ToListAsync();
        }

        public async Task<IReadOnlyList<string>> GetSectorsAsync()
        {
            return await this.projects
                .AllAsNoTracking()
                .Where(x => x.IsVisible)
                .Select(x => x.Sector)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();
        }
    }
}
