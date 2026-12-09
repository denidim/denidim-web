namespace DenidimWeb.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The example sites, each with the service it shows, the kinds of business it stands under
    // and the add-ons it shows on top of its service. Runs after the services, the add-ons and
    // the kinds.
    //
    // An example is known by its slug, and added only when no example has its slug yet. It is
    // added whole: with the texts of its page (PortfolioProjectPages) and its pairs. One that
    // is there is left as it is: once the site is live it is changed in the admin panel, and a
    // start of the site must not put the first texts back. A change from code to an example
    // that is there is made by a migration.
    //
    // The order is the order of the cards: the site in daily use first, then what a site like
    // each one costs, the dearest first.
    internal class PortfolioProjectsSeeder : ISeeder
    {
        public void Seed(ApplicationDbContext dbContext)
        {
            var known = new Known
            {
                Taken = Taken(dbContext).ToList(),
                Services = Services(dbContext).ToDictionary(x => x.Slug),
                Sectors = Sectors(dbContext).ToDictionary(x => x.Slug),
                Places = Places(dbContext).ToDictionary(x => x.Slug),
                AddOns = AddOns(dbContext).ToDictionary(x => x.Code),
            };

            dbContext.PortfolioProjects.AddRange(Missing(known));
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            var known = new Known
            {
                Taken = await Taken(dbContext).ToListAsync(cancellationToken),
                Services = await Services(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken),
                Sectors = await Sectors(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken),
                Places = await Places(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken),
                AddOns = await AddOns(dbContext).ToDictionaryAsync(x => x.Code, cancellationToken),
            };

            dbContext.PortfolioProjects.AddRange(Missing(known));
        }

        // The examples of the list whose slug is not taken, each with the texts of its page.
        internal static List<PortfolioProject> Missing(Known known)
        {
            Dictionary<string, PortfolioProjectPages.ProjectPage> pages = PortfolioProjectPages.All().ToDictionary(x => x.Slug);

            List<PortfolioProject> missing = All(known).Where(x => !known.Taken.Contains(x.Slug)).ToList();
            foreach (PortfolioProject project in missing)
            {
                if (pages.TryGetValue(project.Slug, out PortfolioProjectPages.ProjectPage page))
                {
                    page.WriteTextsTo(project);
                }
            }

            return missing;
        }

        internal static IReadOnlyList<PortfolioProject> All(Known known)
        {
            Service website = known.Services[ServiceSlugs.Website];
            Service booking = known.Services[ServiceSlugs.WebsiteWithBooking];
            Service shop = known.Services[ServiceSlugs.OnlineShop];
            Service system = known.Services[ServiceSlugs.CustomSystem];

            Sector tradesmen = known.Sectors[SectorSlugs.Tradesmen];
            Sector plumbers = known.Sectors[SectorSlugs.Plumbers];
            Sector garages = known.Sectors[SectorSlugs.Garages];
            Sector carpetCleaners = known.Sectors[SectorSlugs.CarpetCleaners];
            Sector salons = known.Sectors[SectorSlugs.Salons];
            Sector shops = known.Sectors[SectorSlugs.Shops];
            Sector artists = known.Sectors[SectorSlugs.Artists];
            Sector consultancies = known.Sectors[SectorSlugs.Consultancies];

            Place surrey = known.Places.GetValueOrDefault(PlaceSlugs.Surrey);

            AddOn extraPage = known.AddOns[AddOnCodes.ExtraPage];

            return new[]
            {
                Project(
                    "plumbing-handyman-surrey",
                    "Plumbing Handyman Surrey",
                    "Plumbing Handyman Surrey, a Booking System in Daily Use",
                    "The website and booking system of a working plumbing and handyman firm in Surrey: instant prices, online booking, card payment, invoices and an order book. Built by us.",
                    "Plumbing Handyman Surrey: booking, payments and an order book.",
                    "Online booking, instant quotes, card payments and an admin panel. Built by us and in daily use.",
                    "https://plumbing-handyman-surrey.co.uk",
                    isExample: false,
                    order: 1,
                    service: system,
                    sectors: new[] { tradesmen, plumbers },
                    place: surrey),
                Project(
                    "pitch-circle-wheels",
                    "Pitch Circle Wheels",
                    "Pitch Circle Wheels, an Example Online Shop for Alloy Wheels",
                    "An example online shop for alloy wheels: pick your car and see only the sets that fit, try them on, and fill a basket. Open it and try it.",
                    "Pitch Circle Wheels: a shop that knows which wheels fit your car.",
                    "Sixteen sets of alloy wheels, a list that narrows by car, size, finish and price, and a basket.",
                    "https://pitch-circle.denidimweb.co.uk",
                    isExample: true,
                    order: 2,
                    service: shop,
                    sectors: new[] { shops }),
                Project(
                    "deyana-art",
                    "Deyana Art",
                    "Deyana Art, an Example Online Shop for Handmade Pieces",
                    "An example online shop for a maker: a piece made once is sold once, sold work is kept on show, and commissions have a page. Open it and paint the poppy.",
                    "Deyana Art: a shop for work that exists once.",
                    "Twenty handmade pieces, fifteen of them made once. Sold work stays on show, and commissions come in through a page of their own.",
                    "https://deyana-art.denidimweb.co.uk",
                    isExample: true,
                    order: 3,
                    service: shop,
                    sectors: new[] { artists, shops }),
                Project(
                    "three-ramps-garage",
                    "Three Ramps Garage",
                    "Three Ramps Garage, an Example Garage Website with Booking",
                    "An example website for an independent garage: a fixed price for every job, an MOT booked on a free hour and a service booked as a day to leave the car. Open it and try it.",
                    "Three Ramps Garage: a fixed price and a booking for every job.",
                    "Fifteen pages, a fixed price for every job, and a calendar where an MOT takes a free hour and a service takes a day.",
                    "https://three-ramps.denidimweb.co.uk",
                    isExample: true,
                    order: 4,
                    service: booking,
                    sectors: new[] { garages }),
                Project(
                    "brightpile-carpet-cleaning",
                    "Brightpile Carpet Cleaning",
                    "Brightpile, an Example Carpet Cleaner's Website with Booking",
                    "An example website for a carpet cleaner: the price adds up room by room and the customer picks a day and a free hour. Open it and try it.",
                    "Brightpile Carpet Cleaning: a price by the room and an hour to book.",
                    "Thirteen pages. The price adds up as the rooms are tapped, and the customer picks a day and a free hour.",
                    "https://brightpile.denidimweb.co.uk",
                    isExample: true,
                    order: 5,
                    service: booking,
                    sectors: new[] { carpetCleaners, tradesmen }),
                Project(
                    "zorie-immersive-studio",
                    "Zorie Immersive Studio",
                    "Zorie Immersive Studio, an Example Consultancy Website",
                    "An example website for a consultancy that plans studios and presentation rooms: six projects, four partners and a stage you light yourself. Open it and try it.",
                    "Zorie Immersive Studio: a website at the level of its clients.",
                    "Twelve pages for a consultancy that plans studios and presentation rooms: six projects, four partners and a stage you light yourself.",
                    "https://zorie.denidimweb.co.uk",
                    isExample: true,
                    order: 6,
                    service: website,
                    sectors: new[] { consultancies },
                    addOns: new[] { new PortfolioProjectAddOn { AddOn = extraPage, Count = 6 } }),
                Project(
                    "topcoat-and-tea",
                    "Topcoat & Tea",
                    "Topcoat & Tea, an Example Website for a Home Nail Salon",
                    "An example website for a nail salon run from home: six pages with the treatments and prices, a gallery and a form. Open it and try the shades.",
                    "Topcoat & Tea: six pages for a salon run from home.",
                    "Six pages for a nail salon run from home: treatments and prices, a gallery, what to know before you come, and a form.",
                    "https://topcoat-and-tea.denidimweb.co.uk",
                    isExample: true,
                    order: 7,
                    service: website,
                    sectors: new[] { salons }),
            };
        }

        // One example, with its two pictures named by its slug: a screen on a computer and one
        // on a phone, under wwwroot/img/work.
        private static PortfolioProject Project(
            string slug,
            string name,
            string title,
            string description,
            string heading,
            string summary,
            string url,
            bool isExample,
            int order,
            Service service,
            Sector[] sectors,
            PortfolioProjectAddOn[] addOns = null,
            Place place = null)
        {
            var project = new PortfolioProject
            {
                Slug = slug,
                Name = name,
                MetaTitle = title,
                MetaDescription = description,
                Heading = heading,
                Summary = summary,
                Url = url,
                DesktopImagePath = "/img/work/" + slug + "-desktop.webp",
                MobileImagePath = "/img/work/" + slug + "-phone.webp",
                IsExample = isExample,
                DisplayOrder = order,
                IsVisible = true,
                Place = place,
                Services = { service },
            };

            foreach (Sector sector in sectors)
            {
                project.Sectors.Add(sector);
            }

            foreach (PortfolioProjectAddOn addOn in addOns ?? Array.Empty<PortfolioProjectAddOn>())
            {
                project.AddOns.Add(addOn);
            }

            return project;
        }

        // The slugs that are taken, a deleted example's included. Its address is still taken,
        // and an example that was taken down on purpose is not brought back by the next start.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.PortfolioProjects.IgnoreQueryFilters().Select(x => x.Slug);
        }

        // A deleted service, kind or add-on is read too, so that the list can still name it.
        private static IQueryable<Service> Services(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters();
        }

        private static IQueryable<Sector> Sectors(ApplicationDbContext dbContext)
        {
            return dbContext.Sectors.IgnoreQueryFilters();
        }

        private static IQueryable<Place> Places(ApplicationDbContext dbContext)
        {
            return dbContext.Places.IgnoreQueryFilters();
        }

        // An add-on made in the admin panel has no code, and the list names none of those.
        private static IQueryable<AddOn> AddOns(ApplicationDbContext dbContext)
        {
            return dbContext.AddOns.IgnoreQueryFilters().Where(x => x.Code != null);
        }

        // What the list is tied to, read from the database before it is written.
        internal sealed class Known
        {
            public ICollection<string> Taken { get; set; }

            public IReadOnlyDictionary<string, Service> Services { get; set; }

            public IReadOnlyDictionary<string, Sector> Sectors { get; set; }

            public IReadOnlyDictionary<string, Place> Places { get; set; }

            public IReadOnlyDictionary<string, AddOn> AddOns { get; set; }
        }
    }
}
