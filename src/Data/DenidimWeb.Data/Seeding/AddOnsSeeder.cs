namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The add-ons and the services each one goes with. Runs after ServicesSeeder.
    //
    // An add-on is known by its code (AddOnCodes), which the admin panel cannot change. Each
    // add-on of the list whose code no row has is added, and a row that is there is not
    // touched: a renamed add-on keeps its code and is not added again under its first name, and
    // a deleted one keeps its row and is not brought back.
    //
    // Each add-on's number is its place on the page, written beside it and not taken from its
    // place in the list: a place moves when an add-on is put in the middle, a number does not.
    // The numbers go up in tens to leave room between two add-ons.
    internal class AddOnsSeeder : ISeeder
    {
        public void Seed(ApplicationDbContext dbContext)
        {
            List<string> taken = Taken(dbContext).ToList();
            Dictionary<string, Service> services = Services(dbContext).ToDictionary(x => x.Slug);

            dbContext.AddOns.AddRange(Missing(taken, services));
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            List<string> taken = await Taken(dbContext).ToListAsync(cancellationToken);
            Dictionary<string, Service> services = await Services(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken);

            dbContext.AddOns.AddRange(Missing(taken, services));
        }

        // The add-ons of the list whose code is not taken.
        internal static IEnumerable<AddOn> Missing(ICollection<string> taken, IReadOnlyDictionary<string, Service> services)
        {
            return All(services).Where(x => !taken.Contains(x.Code));
        }

        internal static IReadOnlyList<AddOn> All(IReadOnlyDictionary<string, Service> services)
        {
            Service website = services[ServiceSlugs.Website];
            Service booking = services[ServiceSlugs.WebsiteWithBooking];
            Service shop = services[ServiceSlugs.OnlineShop];

            return new[]
            {
                new AddOn
                {
                    Code = AddOnCodes.ExtraPage,
                    Name = "An extra page",
                    Price = 90,
                    IsPriceFrom = true,
                    DisplayOrder = 10,
                    IsVisible = true,
                    Services = { website, booking, shop },
                },
                new AddOn
                {
                    Code = AddOnCodes.CardPayment,
                    Name = "Card payment at booking, for example a £50 deposit",
                    Price = 600,
                    IsPriceFrom = true,
                    DisplayOrder = 20,
                    IsVisible = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Code = AddOnCodes.Invoices,
                    Name = "Invoices as PDF, sent by email",
                    Price = 500,
                    IsPriceFrom = true,
                    DisplayOrder = 30,
                    IsVisible = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Code = AddOnCodes.StaffCalendars,
                    Name = "A separate calendar for each member of staff, up to 5",
                    Price = 400,
                    IsPriceFrom = true,
                    DisplayOrder = 40,
                    IsVisible = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Code = AddOnCodes.Reminder,
                    Name = "A reminder by email for any service that comes round again, for example an MOT or a boiler service",
                    Price = 600,
                    IsPriceFrom = true,
                    DisplayOrder = 45,
                    IsVisible = true,
                    Services = { booking },
                },
                new AddOn
                {
                    Code = AddOnCodes.CustomerAccounts,
                    Name = "Customer accounts with a password",
                    Price = 600,
                    IsPriceFrom = true,
                    DisplayOrder = 50,
                    IsVisible = true,
                    Services = { booking, shop },
                },
                new AddOn
                {
                    Code = AddOnCodes.ProductVariants,
                    Name = "Product variants with their own stock (sizes, colours)",
                    Price = 500,
                    IsPriceFrom = true,
                    DisplayOrder = 60,
                    IsVisible = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Code = AddOnCodes.DiscountCodes,
                    Name = "Discount codes",
                    Price = 300,
                    IsPriceFrom = true,
                    DisplayOrder = 70,
                    IsVisible = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Code = AddOnCodes.DeliveryByWeight,
                    Name = "Delivery priced by weight",
                    Price = 300,
                    IsPriceFrom = true,
                    DisplayOrder = 80,
                    IsVisible = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Code = AddOnCodes.MoreProducts,
                    Name = "Entering more products",
                    Price = 60,
                    IsPriceFrom = false,
                    PriceNote = "for each 20",
                    DisplayOrder = 90,
                    IsVisible = true,
                    Services = { shop },
                },
                new AddOn
                {
                    Code = AddOnCodes.ProgramLink,
                    Name = "A link to another program (accounting, stock, eBay)",
                    Price = 500,
                    IsPriceFrom = true,
                    DisplayOrder = 100,
                    IsVisible = true,
                    Services = { booking, shop },
                },
            };
        }

        // The codes that are taken, a deleted add-on's included.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.AddOns.IgnoreQueryFilters().Select(x => x.Code);
        }

        // A deleted service is read too, so that the list can still name it.
        private static IQueryable<Service> Services(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters();
        }
    }
}
