namespace DenidimWeb.Services.Data.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels;

    using Microsoft.EntityFrameworkCore;

    public class ServicesService : IServicesService
    {
        private readonly IDeletableEntityRepository<Service> services;

        public ServicesService(IDeletableEntityRepository<Service> services)
        {
            this.services = services;
        }

        public async Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
        {
            return await this.services
                .AllAsNoTracking()
                .Where(x => x.IsVisible)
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
