namespace DenidimWeb.Services.Data.Sectors
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels;

    using Microsoft.EntityFrameworkCore;

    public class SectorsService : ISectorsService
    {
        private readonly IDeletableEntityRepository<Sector> sectors;

        public SectorsService(IDeletableEntityRepository<Sector> sectors)
        {
            this.sectors = sectors;
        }

        public async Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
        {
            return await this.sectors
                .AllAsNoTracking()
                .Where(SectorPageRule.HasPage)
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
