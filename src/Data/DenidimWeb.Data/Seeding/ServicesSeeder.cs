namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Storage;

    // The eight services the business sells, in the order they are sold in: first what is
    // built, each a step up from the one before, then what is done every month.
    //
    // A service is known by its slug, and added only when no service has its slug yet. It is
    // added whole: with the texts of its page and its place on the ladder (ServicePages). One
    // that is there is left as it is: once the site is live its texts and its price are changed
    // in the admin panel, and a start of the site must not put the first ones back. A change
    // from code to a service that is there is made by a migration.
    //
    // A title and a description name the service's price by the mark {price}, never as a
    // number: the page writes there the price the service has that day (PriceMarks in the
    // services).
    internal class ServicesSeeder : ISeeder
    {
        // The ladder has a loop: the website leads to the website with booking, which stands on
        // the website. EF cannot insert two rows that point at each other in one save, so the
        // services are saved first and their steps after. The two saves are one transaction, so
        // that a start stopped between them leaves no service without its steps.
        //
        // EF runs the seeding inside a transaction of its own, except after Migrate has just
        // applied migrations: it commits them before it seeds. So the two saves join EF's
        // transaction when there is one, and get one of their own when there is not. A second
        // transaction on the same connection would be refused.
        public void Seed(ApplicationDbContext dbContext)
        {
            List<Service> added = Missing(Taken(dbContext).ToList());
            if (added.Count == 0)
            {
                return;
            }

            using IDbContextTransaction own = dbContext.Database.CurrentTransaction == null
                ? dbContext.Database.BeginTransaction()
                : null;

            dbContext.Services.AddRange(added);
            dbContext.SaveChanges();

            WriteSteps(added, Services(dbContext).ToDictionary(x => x.Slug));
            dbContext.SaveChanges();

            own?.Commit();
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            List<Service> added = Missing(await Taken(dbContext).ToListAsync(cancellationToken));
            if (added.Count == 0)
            {
                return;
            }

            await using IDbContextTransaction own = dbContext.Database.CurrentTransaction == null
                ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
                : null;

            dbContext.Services.AddRange(added);
            await dbContext.SaveChangesAsync(cancellationToken);

            WriteSteps(added, await Services(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken));
            await dbContext.SaveChangesAsync(cancellationToken);

            if (own != null)
            {
                await own.CommitAsync(cancellationToken);
            }
        }

        // The services of the list whose slug is not taken, each with the texts of its page.
        internal static List<Service> Missing(ICollection<string> taken)
        {
            Dictionary<string, ServicePages.ServicePage> pages = ServicePages.All().ToDictionary(x => x.Slug);

            List<Service> missing = All().Where(x => !taken.Contains(x.Slug)).ToList();
            foreach (Service service in missing)
            {
                if (pages.TryGetValue(service.Slug, out ServicePages.ServicePage page))
                {
                    page.WriteTextsTo(service);
                }
            }

            return missing;
        }

        // Ties each service just added to its neighbours on the ladder. Only those: the steps
        // of a service that was there are its own, and may have been changed on purpose.
        internal static void WriteSteps(IEnumerable<Service> added, IReadOnlyDictionary<string, Service> services)
        {
            Dictionary<string, ServicePages.ServicePage> pages = ServicePages.All().ToDictionary(x => x.Slug);

            foreach (Service service in added)
            {
                if (pages.TryGetValue(service.Slug, out ServicePages.ServicePage page))
                {
                    page.WriteStepsTo(service, services);
                }
            }
        }

        internal static IReadOnlyList<Service> All()
        {
            return new[]
            {
                new Service
                {
                    Slug = ServiceSlugs.Website,
                    Name = "Website for a small firm",
                    MetaTitle = "Small Business Website {price}, Pay Once and Own It",
                    MetaDescription = "A custom website of up to 6 pages for a small UK firm, {price}. We write the texts, it works on a phone, and the code, domain and content are yours.",
                    Heading = "A website for your small business.",
                    Summary = "Up to 6 pages with your logo and colours, an enquiry form, set-up for Google and email on your domain.",
                    Group = ServiceGroup.Built,
                    Price = 750,
                    IsPriceFrom = true,
                    DisplayOrder = 1,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.WebsiteWithBooking,
                    Name = "Website with booking and quotes",
                    MetaTitle = "Website with Online Booking and a Quote Calculator {price}",
                    MetaDescription = "A website where your customers book a free hour or get a price online, {price}. Up to 15 pages, and a panel where you see every booking.",
                    Heading = "Website with booking and quotes.",
                    Summary = "Everything in 01, plus online booking or a quote calculator, up to 15 pages and a panel for the owner.",
                    Group = ServiceGroup.Built,
                    Price = 2500,
                    IsPriceFrom = true,
                    DisplayOrder = 2,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.OnlineShop,
                    Name = "Online shop",
                    MetaTitle = "Online Shop for a Small Business {price}",
                    MetaDescription = "An online shop with a catalogue, a basket and card payment, {price}. We enter your first 20 products and you run the rest from your own panel.",
                    Heading = "An online shop for your small business.",
                    Summary = "Everything in 01, plus a catalogue, a basket, card payment and a panel for products and orders.",
                    Group = ServiceGroup.Built,
                    Price = 3000,
                    IsPriceFrom = true,
                    DisplayOrder = 3,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.CustomSystem,
                    Name = "Custom system",
                    MetaTitle = "Bespoke Booking and Job Systems {price}",
                    MetaDescription = "Booking, orders, invoices and reports in one program built around the way your firm works, {price}. A fixed price in writing before we start.",
                    Heading = "A bespoke system, built around the way your firm works.",
                    Summary = "A program built around the way your firm works. A written description first, then a fixed price.",
                    Group = ServiceGroup.Built,
                    Price = 5000,
                    IsPriceFrom = true,
                    DescriptionPrice = 500,
                    DisplayOrder = 4,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.BusinessOnline,
                    Name = "Business online",
                    MetaTitle = "Google Business Profile Set-up, {price}",
                    MetaDescription = "Your Google Business Profile made or tidied, up to three email addresses on your own domain, and three legal pages, for {price}. Every account in your name.",
                    Heading = "Your business online: Google profile, email and legal pages.",
                    Summary = "For a firm that already has a website: email on your domain, a tidy Google profile and the legal pages.",
                    Group = ServiceGroup.Built,
                    Price = 350,
                    IsPriceFrom = false,
                    DisplayOrder = 5,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.Support,
                    Name = "Monthly support",
                    MetaTitle = "Website Support Packages {price} a Month",
                    MetaDescription = "Hosting, backups, updates, monitoring and small changes done within two working days, {price} a month. Stop with 30 days' notice and the site stays yours.",
                    Heading = "Monthly website support and maintenance.",
                    Summary = "Hosting, backups, updates and monitoring, with small changes done within two working days.",
                    Group = ServiceGroup.Monthly,
                    Price = 35,
                    IsPriceFrom = true,
                    HourPrice = 60,
                    DisplayOrder = 6,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.LocalSeo,
                    Name = "Local SEO",
                    MetaTitle = "Local SEO for Trades and Local Firms, {price} a Month",
                    MetaDescription = "Local SEO for one town and the towns next to it, {price} a month with no set-up fee. A report every month: times shown on Google, clicks and calls.",
                    Heading = "Local SEO for trades and local firms.",
                    Summary = "For one town and the towns next to it. The heavy work in the first month, a report every month.",
                    Group = ServiceGroup.Monthly,
                    Price = 240,
                    IsPriceFrom = false,
                    DisplayOrder = 7,
                    IsVisible = true,
                },
                new Service
                {
                    Slug = ServiceSlugs.SocialMedia,
                    Name = "Social media",
                    MetaTitle = "Social Media for Local Firms, {price} a Month",
                    MetaDescription = "8 posts a month on Facebook and Instagram, each with a picture and text you approve first, and a calendar for your local groups. {price} a month.",
                    Heading = "Social media for local firms.",
                    Summary = "8 posts a month on Facebook and Instagram, and a plan for your local groups.",
                    Group = ServiceGroup.Monthly,
                    Price = 180,
                    IsPriceFrom = false,
                    DisplayOrder = 8,
                    IsVisible = true,
                },
            };
        }

        // A deleted service counts as there. Its address is still taken, and a service that was
        // taken down on purpose is not brought back by the next start.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters().Select(x => x.Slug);
        }

        // A deleted service is read too: a new one may still name it as its step.
        private static IQueryable<Service> Services(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters();
        }
    }
}
