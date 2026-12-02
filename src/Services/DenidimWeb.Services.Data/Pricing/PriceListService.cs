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
        private readonly IDeletableEntityRepository<AddOn> addOns;

        public PriceListService(
            IDeletableEntityRepository<SupportLevel> supportLevels,
            IDeletableEntityRepository<AddOn> addOns)
        {
            this.supportLevels = supportLevels;
            this.addOns = addOns;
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

        public async Task<IReadOnlyList<AddOnViewModel>> GetAddOnsAsync()
        {
            // An add-on is read with the services it goes with that are shown, in the order
            // the services are sold in.
            List<AddOn> shown = await this.addOns
                .AllAsNoTracking()
                .Where(x => x.IsVisible)
                .Include(x => x.Services.Where(service => service.IsVisible).OrderBy(service => service.DisplayOrder))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync();

            // One that is left with no service has nothing to be added to, so it is not on
            // the list.
            return shown
                .Where(x => x.Services.Count > 0)
                .Select(x => new AddOnViewModel
                {
                    Name = x.Name,
                    Price = PriceText.Of(x.Price, x.IsPriceFrom, x.PriceNote),
                    GoesWith = string.Join(", ", x.Services.Select(service => service.Name)),
                })
                .ToList();
        }
    }
}
