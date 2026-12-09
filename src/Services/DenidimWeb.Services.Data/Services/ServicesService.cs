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
        // The services whose prices the pages name inside their sentences.
        private static readonly string[] NamedInSentences =
        {
            ServiceSlugs.Website,
            ServiceSlugs.WebsiteWithBooking,
            ServiceSlugs.OnlineShop,
            ServiceSlugs.CustomSystem,
            ServiceSlugs.BusinessOnline,
            ServiceSlugs.Support,
            ServiceSlugs.LocalSeo,
            ServiceSlugs.SocialMedia,
        };

        private readonly IDeletableEntityRepository<Service> services;

        public ServicesService(IDeletableEntityRepository<Service> services)
        {
            this.services = services;
        }

        public async Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync()
        {
            return await this.services
                .AllAsNoTracking()
                .Where(ServicePageRule.HasPage)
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
                    Price = PriceText.Of(service.Price, service.IsPriceFrom),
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
            //
            // Only the prices are read: the texts of a service's page stay in the database.
            Dictionary<string, NamedPrices> rows = await this.services
                .AllAsNoTrackingWithDeleted()
                .Where(x => NamedInSentences.Contains(x.Slug))
                .Select(x => new NamedPrices
                {
                    Slug = x.Slug,
                    Price = x.Price,
                    Description = x.DescriptionPrice,
                    Hour = x.HourPrice,
                })
                .ToDictionaryAsync(x => x.Slug);

            decimal website = PricesOf(rows, ServiceSlugs.Website).Price;
            decimal websiteWithBooking = PricesOf(rows, ServiceSlugs.WebsiteWithBooking).Price;
            decimal onlineShop = PricesOf(rows, ServiceSlugs.OnlineShop).Price;
            NamedPrices customSystem = PricesOf(rows, ServiceSlugs.CustomSystem);
            NamedPrices support = PricesOf(rows, ServiceSlugs.Support);

            return new ServicePricesViewModel
            {
                BusinessOnline = PriceText.Pounds(PricesOf(rows, ServiceSlugs.BusinessOnline).Price),
                Website = PriceText.Pounds(website),
                WebsiteInThree = PriceText.Pounds(decimal.Round(website / 3, 2)),
                WebsiteWithBooking = PriceText.Pounds(websiteWithBooking),
                OnlineShop = PriceText.Pounds(onlineShop),
                CustomSystem = PriceText.Pounds(customSystem.Price),

                // Moving up costs the difference: the customer has already paid for the website.
                MoveUpToBooking = PriceText.Pounds(websiteWithBooking - website),
                MoveUpToShop = PriceText.Pounds(onlineShop - website),
                Support = PriceText.Pounds(support.Price),
                LocalSeo = PriceText.Pounds(PricesOf(rows, ServiceSlugs.LocalSeo).Price),
                SocialMedia = PriceText.Pounds(PricesOf(rows, ServiceSlugs.SocialMedia).Price),

                // These two may be missing from a row. A page then leaves the sentence off.
                Description = PoundsOrNothing(customSystem.Description),
                Hour = PoundsOrNothing(support.Hour),
            };
        }

        // The seeder adds these services on every start, so one that is missing means the
        // database was never seeded. Said in words, not left to "the given key was not present".
        private static NamedPrices PricesOf(Dictionary<string, NamedPrices> rows, string slug)
        {
            if (!rows.TryGetValue(slug, out NamedPrices prices))
            {
                throw new InvalidOperationException("The service \"" + slug + "\" is not in the database, and a page names its price.");
            }

            return prices;
        }

        private static string PoundsOrNothing(decimal? amount)
        {
            return amount == null ? null : PriceText.Pounds(amount.Value);
        }

        // What the row of a service holds in pounds.
        private sealed class NamedPrices
        {
            public string Slug { get; set; }

            public decimal Price { get; set; }

            public decimal? Description { get; set; }

            public decimal? Hour { get; set; }
        }
    }
}
