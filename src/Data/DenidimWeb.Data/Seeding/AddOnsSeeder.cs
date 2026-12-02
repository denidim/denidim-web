namespace DenidimWeb.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The ten add-ons and the services each one goes with. Runs after ServicesSeeder.
    //
    // They are added once, to a table that has never held an add-on. An add-on has no address
    // to know it by, and its name can be changed in the admin panel. On a later start nothing
    // tells a renamed add-on from a missing one, so adding "the missing ones" would bring back
    // what was renamed or deleted.
    internal class AddOnsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (await dbContext.AddOns.IgnoreQueryFilters().AnyAsync())
            {
                return;
            }

            Dictionary<string, Service> services = await dbContext.Services
                .IgnoreQueryFilters()
                .ToDictionaryAsync(x => x.Slug);

            Service website = services[ServicesSeeder.Website];
            Service booking = services[ServicesSeeder.WebsiteWithBooking];
            Service shop = services[ServicesSeeder.OnlineShop];

            var addOns = new[]
            {
                new AddOn
                {
                    Name = "An extra page",
                    Price = 90,
                    IsPriceFrom = true,
                    Services = { website, booking, shop },
                },
                new AddOn
                {
                    Name = "Card payment at booking, for example a £50 deposit",
                    Price = 600,
                    IsPriceFrom = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Name = "Invoices as PDF, sent by email",
                    Price = 500,
                    IsPriceFrom = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Name = "A separate calendar for each member of staff, up to 5",
                    Price = 400,
                    IsPriceFrom = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Name = "Customer accounts with a password",
                    Price = 600,
                    IsPriceFrom = true,
                    Services = { booking, shop },
                },
                new AddOn
                {
                    Name = "Product variants with their own stock (sizes, colours)",
                    Price = 500,
                    IsPriceFrom = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Name = "Discount codes",
                    Price = 300,
                    IsPriceFrom = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Name = "Delivery priced by weight",
                    Price = 300,
                    IsPriceFrom = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Name = "Entering more products",
                    Price = 60,
                    IsPriceFrom = false,
                    PriceNote = "for each 20",
                    Services = { shop },
                },
                new AddOn
                {
                    Name = "A link to another program (accounting, stock, eBay)",
                    Price = 500,
                    IsPriceFrom = true,
                    Services = { booking, shop },
                },
            };

            // They are shown in the order they are written in above.
            for (var i = 0; i < addOns.Length; i++)
            {
                addOns[i].DisplayOrder = i + 1;
                addOns[i].IsVisible = true;
                await dbContext.AddOns.AddAsync(addOns[i]);
            }
        }
    }
}
