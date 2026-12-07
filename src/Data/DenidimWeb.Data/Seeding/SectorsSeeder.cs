namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The kinds of business the sites are made for, each with the services that suit it and the
    // one it starts with. Runs after ServicesSeeder.
    //
    // A kind is known by its slug, and added only when no kind has its slug yet. It is added
    // whole: with the texts of its page (SectorPages) and its services. One that is there is
    // left as it is: once the site is live its texts are changed in the admin panel, and a
    // start of the site must not put the first ones back. A change from code to a kind that is
    // there is made by a migration.
    //
    // A title and a description name the price of the service the kind starts with by the mark
    // {price}, never as a number.
    internal class SectorsSeeder : ISeeder
    {
        public void Seed(ApplicationDbContext dbContext)
        {
            List<string> taken = Taken(dbContext).ToList();
            Dictionary<string, Service> services = Services(dbContext).ToDictionary(x => x.Slug);

            dbContext.Sectors.AddRange(Missing(taken, services));
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            List<string> taken = await Taken(dbContext).ToListAsync(cancellationToken);
            Dictionary<string, Service> services = await Services(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken);

            dbContext.Sectors.AddRange(Missing(taken, services));
        }

        // The kinds of the list whose slug is not taken, each with the texts of its page.
        internal static List<Sector> Missing(ICollection<string> taken, IReadOnlyDictionary<string, Service> services)
        {
            Dictionary<string, SectorPages.SectorPage> pages = SectorPages.All().ToDictionary(x => x.Slug);

            List<Sector> missing = All(services).Where(x => !taken.Contains(x.Slug)).ToList();
            foreach (Sector sector in missing)
            {
                if (pages.TryGetValue(sector.Slug, out SectorPages.SectorPage page))
                {
                    page.WriteTextsTo(sector);
                }
            }

            return missing;
        }

        internal static IReadOnlyList<Sector> All(IReadOnlyDictionary<string, Service> services)
        {
            Service website = services[ServiceSlugs.Website];
            Service booking = services[ServiceSlugs.WebsiteWithBooking];
            Service shop = services[ServiceSlugs.OnlineShop];
            Service system = services[ServiceSlugs.CustomSystem];
            Service businessOnline = services[ServiceSlugs.BusinessOnline];
            Service support = services[ServiceSlugs.Support];
            Service localSeo = services[ServiceSlugs.LocalSeo];
            Service socialMedia = services[ServiceSlugs.SocialMedia];

            return new[]
            {
                new Sector
                {
                    Slug = SectorSlugs.Tradesmen,
                    Name = "Tradesmen",
                    MetaTitle = "Website Design for Tradesmen {price}, Pay Once and Own It",
                    MetaDescription = "Websites for plumbers, electricians, builders and other trades, {price}. One fixed price, and the site is yours. See one that takes bookings every day.",
                    Heading = "Website design for tradesmen.",
                    StartService = website,
                    Services = { website, booking, system, businessOnline, localSeo },
                    DisplayOrder = 1,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.Plumbers,
                    Name = "Plumbers and heating",
                    MetaTitle = "Web Design for Plumbers and Heating Engineers {price}",
                    MetaDescription = "Websites for plumbers and heating engineers, {price}, from the people who built a working plumbing firm's own booking system. Pay once and own it.",
                    Heading = "Web design for plumbers and heating engineers.",
                    StartService = website,
                    Services = { website, booking, system, businessOnline, localSeo },
                    DisplayOrder = 2,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.Garages,
                    Name = "Garages",
                    MetaTitle = "Garage Website Design with MOT and Service Booking {price}",
                    MetaDescription = "A website for an independent garage, {price}: a fixed price for each job, and customers book an MOT or a service themselves. Pay once and own it.",
                    Heading = "Garage website design, with MOT and service booking.",
                    StartService = booking,
                    Services = { website, booking, businessOnline, localSeo },
                    DisplayOrder = 3,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.CarpetCleaners,
                    Name = "Carpet cleaners",
                    MetaTitle = "Carpet Cleaning Website Design {price}, Pay Once and Own It",
                    MetaDescription = "Websites for carpet and upholstery cleaners, {price}. See one where the price adds up room by room and the customer picks a free hour.",
                    Heading = "Website design for carpet cleaners.",
                    StartService = website,
                    Services = { website, booking, businessOnline, localSeo },
                    DisplayOrder = 4,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.Salons,
                    Name = "Nail and beauty salons",
                    MetaTitle = "Salon Website Design for Nail and Beauty Salons {price}",
                    MetaDescription = "Websites for nail techs, beauty rooms and salons run from home, {price}. Your treatments, your prices and your own work, on a site that's yours.",
                    Heading = "Website design for nail and beauty salons.",
                    StartService = website,
                    Services = { website, booking, businessOnline, socialMedia },
                    DisplayOrder = 5,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.Shops,
                    Name = "Shops",
                    MetaTitle = "Websites for Independent Shops: Sell Online {price}",
                    MetaDescription = "An online shop for an independent retailer, {price}: your products, a basket and card payment, on a site you own. Open two example shops and try them.",
                    Heading = "Websites for independent shops.",
                    StartService = shop,
                    Services = { shop, support, socialMedia },
                    DisplayOrder = 6,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.Artists,
                    Name = "Artists",
                    MetaTitle = "Website Design for Artists and Makers {price}",
                    MetaDescription = "Websites for artists and makers, {price}: a portfolio of your work, or a shop where each piece is sold once and commissions come in through a form.",
                    Heading = "Website design for artists and makers.",
                    StartService = website,
                    Services = { website, shop, socialMedia },
                    DisplayOrder = 7,
                    IsVisible = true,
                },
                new Sector
                {
                    Slug = SectorSlugs.Consultancies,
                    Name = "Consultancies",
                    MetaTitle = "Website Design for Consultancies and Professional Firms {price}",
                    MetaDescription = "Websites for consultancies and small professional firms, {price}: your projects, your people and how you work, with the look your clients expect.",
                    Heading = "Website design for consultancies.",
                    StartService = website,
                    Services = { website, support },
                    DisplayOrder = 8,
                    IsVisible = true,
                },
            };
        }

        // The slugs that are taken, a deleted kind's included. Its address is still taken, and
        // a kind that was taken down on purpose is not brought back by the next start.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.Sectors.IgnoreQueryFilters().Select(x => x.Slug);
        }

        // A deleted service is read too, so that the list can still name it.
        private static IQueryable<Service> Services(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters();
        }
    }
}
