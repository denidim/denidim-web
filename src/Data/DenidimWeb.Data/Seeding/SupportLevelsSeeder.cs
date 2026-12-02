namespace DenidimWeb.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The levels of the monthly support and the services each one looks after. Runs after
    // ServicesSeeder.
    //
    // A level is known by its code (SupportLevelCodes) and added when no row has its code, the
    // way the add-ons are (AddOnsSeeder), with its number written beside it.
    internal class SupportLevelsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            List<string> taken = await dbContext.SupportLevels
                .IgnoreQueryFilters()
                .Select(x => x.Code)
                .ToListAsync();

            Dictionary<string, Service> services = await dbContext.Services
                .IgnoreQueryFilters()
                .ToDictionaryAsync(x => x.Slug);

            dbContext.SupportLevels.AddRange(Missing(taken, services));
        }

        // The levels of the list whose code is not taken.
        internal static IEnumerable<SupportLevel> Missing(ICollection<string> taken, IReadOnlyDictionary<string, Service> services)
        {
            return All(services).Where(x => !taken.Contains(x.Code));
        }

        internal static IReadOnlyList<SupportLevel> All(IReadOnlyDictionary<string, Service> services)
        {
            return new[]
            {
                new SupportLevel
                {
                    Code = SupportLevelCodes.SmallWebsite,
                    Name = "A small website",
                    Includes = "Hosting, the security certificate, backups, updates and monitoring, with up to 2 small changes a month.",
                    Price = 35,
                    IsPriceFrom = false,
                    DisplayOrder = 10,
                    Services = { services[ServiceSlugs.Website] },
                },
                new SupportLevel
                {
                    Code = SupportLevelCodes.BookingOrShop,
                    Name = "A website with booking or a shop",
                    Includes = "Everything in the level for a small website, plus a backup of the database every day and up to 8 small changes a month.",
                    Price = 80,
                    IsPriceFrom = false,
                    DisplayOrder = 20,
                    Services = { services[ServiceSlugs.WebsiteWithBooking], services[ServiceSlugs.OnlineShop] },
                },
                new SupportLevel
                {
                    Code = SupportLevelCodes.CustomSystem,
                    Name = "A custom system",
                    Includes = "Agreed in writing together with the system.",
                    Price = 150,
                    IsPriceFrom = true,
                    DisplayOrder = 30,
                    Services = { services[ServiceSlugs.CustomSystem] },
                },
            };
        }
    }
}
