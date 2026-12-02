namespace DenidimWeb.Services.Data.Services
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Services;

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

        public async Task<ServiceListViewModel> GetListAsync()
        {
            List<Service> shown = await this.services
                .AllAsNoTracking()
                .Where(x => x.IsVisible)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToListAsync();

            var built = new List<ServiceRowViewModel>();
            var monthly = new List<ServiceRowViewModel>();

            // A service's number is its place among the ones shown, counted through both
            // groups. It is not kept in the database: hide a service and the ones after it
            // move up, with no gap in the list.
            for (int index = 0; index < shown.Count; index++)
            {
                Service service = shown[index];
                bool isMonthly = service.Group == ServiceGroup.Monthly;

                var row = new ServiceRowViewModel
                {
                    Number = (index + 1).ToString("00", CultureInfo.InvariantCulture),
                    Name = service.Name,
                    Slug = service.Slug,
                    Summary = service.Summary,
                    Price = service.IsPriceFrom ? PriceText.From(service.Price) : PriceText.Pounds(service.Price),
                    PricePeriod = isMonthly ? PriceText.AMonth : null,
                };

                (isMonthly ? monthly : built).Add(row);
            }

            return new ServiceListViewModel
            {
                Built = built,
                Monthly = monthly,
            };
        }

        public async Task<ServicePricesViewModel> GetPricesAsync()
        {
            // These are read whether or not the service is shown at the moment, a deleted one
            // too. A sentence cannot leave its price out, and a page that failed because a
            // service was hidden would be worse than a sentence that still names it.
            Dictionary<string, decimal> prices = await this.services
                .AllAsNoTrackingWithDeleted()
                .Where(x => x.Slug == ServiceSlugs.Website
                    || x.Slug == ServiceSlugs.WebsiteWithBooking
                    || x.Slug == ServiceSlugs.Support)
                .ToDictionaryAsync(x => x.Slug, x => x.Price);

            decimal website = PriceOf(prices, ServiceSlugs.Website);
            decimal websiteWithBooking = PriceOf(prices, ServiceSlugs.WebsiteWithBooking);

            return new ServicePricesViewModel
            {
                Website = PriceText.Pounds(website),
                WebsiteInThree = PriceText.Pounds(decimal.Round(website / 3, 2)),
                WebsiteWithBooking = PriceText.Pounds(websiteWithBooking),

                // Moving up costs the difference: the customer has already paid for the website.
                MoveUpToBooking = PriceText.Pounds(websiteWithBooking - website),
                Support = PriceText.Pounds(PriceOf(prices, ServiceSlugs.Support)),
            };
        }

        // The seeder adds these services on every start, so one that is missing means the
        // database was never seeded. Said in words, not left to "the given key was not present".
        private static decimal PriceOf(Dictionary<string, decimal> prices, string slug)
        {
            if (!prices.TryGetValue(slug, out decimal price))
            {
                throw new InvalidOperationException("The service \"" + slug + "\" is not in the database, and a page names its price.");
            }

            return price;
        }
    }
}
