namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The counties and towns the business builds pages for, each with the service a firm there
    // usually starts with. Runs after ServicesSeeder and before PortfolioProjectsSeeder.
    //
    // A place is known by its slug, and added only when no place has its slug yet. It is added
    // whole: with the texts of its page (PlacePages). One that is there is left as it is: once
    // the site is live its texts are changed in the admin panel, and a start of the site must
    // not put the first ones back.
    //
    // A title and a description name the price of the service the place starts with by the mark
    // {price}, never as a number.
    internal class PlacesSeeder : ISeeder
    {
        public void Seed(ApplicationDbContext dbContext)
        {
            List<string> taken = Taken(dbContext).ToList();
            Dictionary<string, Service> services = Services(dbContext).ToDictionary(x => x.Slug);

            dbContext.Places.AddRange(Missing(taken, services));
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            List<string> taken = await Taken(dbContext).ToListAsync(cancellationToken);
            Dictionary<string, Service> services = await Services(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken);

            dbContext.Places.AddRange(Missing(taken, services));
        }

        // The places of the list whose slug is not taken, each with the texts of its page.
        internal static List<Place> Missing(ICollection<string> taken, IReadOnlyDictionary<string, Service> services)
        {
            Dictionary<string, PlacePages.PlacePage> pages = PlacePages.All().ToDictionary(x => x.Slug);

            List<Place> missing = All(services).Where(x => !taken.Contains(x.Slug)).ToList();
            foreach (Place place in missing)
            {
                if (pages.TryGetValue(place.Slug, out PlacePages.PlacePage page))
                {
                    page.WriteTextsTo(place);
                }
            }

            return missing;
        }

        internal static IReadOnlyList<Place> All(IReadOnlyDictionary<string, Service> services)
        {
            Service website = services[ServiceSlugs.Website];

            return new[]
            {
                new Place
                {
                    Slug = PlaceSlugs.Surrey,
                    Name = "Surrey",
                    MetaTitle = "Web Design in Surrey {price}, Pay Once and Own It",
                    MetaDescription = "Custom websites, online booking and shops for Surrey businesses, {price}. Pay once and own your site, domain and code. Free homepage concept in 24 hours.",
                    Heading = "Web design in Surrey.",
                    StartService = website,
                    DisplayOrder = 1,
                    IsVisible = true,
                },
            };
        }

        // The slugs that are taken, a deleted place's included. Its address is still taken, and a
        // place that was taken down on purpose is not brought back by the next start.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.Places.IgnoreQueryFilters().Select(x => x.Slug);
        }

        // A deleted service is read too, so that the list can still name it.
        private static IQueryable<Service> Services(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters();
        }
    }
}
