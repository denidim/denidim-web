namespace DenidimWeb.Services.Data.Pricing
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    // Reads what has a price and is not a service. More than one page shows it, and each asks
    // here: read in two places, the same rows would one day be listed in two orders or with
    // their prices written two ways.
    public class PriceListService : IPriceListService
    {
        private readonly IDeletableEntityRepository<SupportLevel> supportLevels;

        public PriceListService(IDeletableEntityRepository<SupportLevel> supportLevels)
        {
            this.supportLevels = supportLevels;
        }

        public async Task<IReadOnlyList<SupportLevelViewModel>> GetSupportLevelsAsync()
        {
            List<SupportLevel> levels = await this.supportLevels
                .AllAsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync();

            return levels
                .Select(x => new SupportLevelViewModel
                {
                    Name = x.Name,
                    Includes = string.IsNullOrEmpty(x.Includes) ? null : x.Includes,
                    Price = PriceText.Of(x.Price, x.IsPriceFrom),
                    PricePeriod = PriceText.AMonth,
                })
                .ToList();
        }
    }
}
