namespace DenidimWeb.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The three levels of the monthly support and the services each one looks after. Runs after
    // ServicesSeeder.
    //
    // They are added once, to a table that has never held a level, for the reason the add-ons
    // are (AddOnsSeeder): a level has no address to know it by, so on a later start nothing
    // tells a renamed level from a missing one.
    internal class SupportLevelsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (await dbContext.SupportLevels.IgnoreQueryFilters().AnyAsync())
            {
                return;
            }

            Dictionary<string, Service> services = await dbContext.Services
                .IgnoreQueryFilters()
                .ToDictionaryAsync(x => x.Slug);

            var levels = new[]
            {
                new SupportLevel
                {
                    Name = "A small website",
                    Includes = "Hosting, the security certificate, backups, updates and monitoring, with up to 2 small changes a month.",
                    Price = 35,
                    IsPriceFrom = false,
                    Services = { services[ServiceSlugs.Website] },
                },
                new SupportLevel
                {
                    Name = "A website with booking or a shop",
                    Includes = "Everything in the level for a small website, plus a backup of the database every day and up to 8 small changes a month.",
                    Price = 80,
                    IsPriceFrom = false,
                    Services = { services[ServiceSlugs.WebsiteWithBooking], services[ServiceSlugs.OnlineShop] },
                },
                new SupportLevel
                {
                    Name = "A custom system",
                    Includes = "Agreed in writing together with the system.",
                    Price = 150,
                    IsPriceFrom = true,
                    Services = { services[ServiceSlugs.CustomSystem] },
                },
            };

            // They are shown in the order they are written in above.
            for (var i = 0; i < levels.Length; i++)
            {
                levels[i].DisplayOrder = i + 1;
                await dbContext.SupportLevels.AddAsync(levels[i]);
            }
        }
    }
}
