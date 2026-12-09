namespace DenidimWeb.Data.Seeding
{
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    // Every seeder, in the order they run. EF calls it after it has brought the database up to
    // date (SeedingOptions), on every start of the site, so every seeder adds only what is not
    // there yet.
    //
    // What each seeder adds is saved before the next one runs: the add-ons, the levels of
    // support and the kinds of business read the services, and the example sites read the
    // services, the add-ons and the kinds.
    internal static class ApplicationDbContextSeeder
    {
        private static readonly ISeeder[] Seeders =
        {
            new RolesSeeder(),
            new ServicesSeeder(),
            new AddOnsSeeder(),
            new SupportLevelsSeeder(),
            new SectorsSeeder(),
            new PlacesSeeder(),
            new PortfolioProjectsSeeder(),
            new FaqsSeeder(),
        };

        // The second value says whether EF changed the database just before. Every seeder looks
        // at what is there instead, so it is not read.
        public static void Seed(DbContext context, bool storeManagementPerformed)
        {
            var dbContext = (ApplicationDbContext)context;

            foreach (ISeeder seeder in Seeders)
            {
                seeder.Seed(dbContext);
                dbContext.SaveChanges();
            }
        }

        public static async Task SeedAsync(DbContext context, bool storeManagementPerformed, CancellationToken cancellationToken)
        {
            var dbContext = (ApplicationDbContext)context;

            foreach (ISeeder seeder in Seeders)
            {
                await seeder.SeedAsync(dbContext, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
