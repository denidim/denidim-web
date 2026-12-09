namespace DenidimWeb.Services.Data.Places
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels;

    using Microsoft.EntityFrameworkCore;

    public class PlacesService : IPlacesService
    {
        private readonly IDeletableEntityRepository<Place> places;

        public PlacesService(IDeletableEntityRepository<Place> places)
        {
            this.places = places;
        }

        public async Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
        {
            return await this.places
                .AllAsNoTracking()
                .Where(PlacePageRule.HasPage)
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
