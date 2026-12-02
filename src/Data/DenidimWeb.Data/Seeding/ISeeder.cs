namespace DenidimWeb.Data.Seeding
{
    using System.Threading;
    using System.Threading.Tasks;

    // One kind of row the database starts with. EF calls the seeding the way the database was
    // asked for: Migrate and EnsureCreated call the first path, MigrateAsync and
    // EnsureCreatedAsync the second, so a seeder has both. What it adds is worked out in one
    // place, and the two paths differ only in how they read.
    internal interface ISeeder
    {
        void Seed(ApplicationDbContext dbContext);

        Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default);
    }
}
