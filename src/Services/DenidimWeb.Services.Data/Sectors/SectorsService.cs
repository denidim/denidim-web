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

        public Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
        {
            return LinksAsync(this.WithPage());
        }

        public Task<IReadOnlyList<PageLinkViewModel>> GetLinksForServiceAsync(string serviceSlug)
        {
            string wanted = serviceSlug?.Trim();

            return LinksAsync(this.WithPage().Where(x => x.Services.Any(service => service.Slug == wanted)));
        }

        private static async Task<IReadOnlyList<PageLinkViewModel>> LinksAsync(IQueryable<Sector> query)
        {
            return await query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .Select(x => new PageLinkViewModel
                {
                    Name = x.Name,
                    Slug = x.Slug,
                })
                .ToListAsync();
        }

        // Only a kind that has a page is ever a link: one with no example to show would lead
        // to "not found" (SectorPageRule).
        private IQueryable<Sector> WithPage()
        {
            return this.sectors.AllAsNoTracking().Where(SectorPageRule.HasPage);
        }
    }
}
