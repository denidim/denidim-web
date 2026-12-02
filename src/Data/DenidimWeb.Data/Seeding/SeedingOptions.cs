namespace DenidimWeb.Data.Seeding
{
    using Microsoft.EntityFrameworkCore;

    // Attaches the seeding to the database, the way Microsoft recommends for EF Core: EF runs it
    // after Migrate, EnsureCreated and "dotnet ef database update", even when there was nothing
    // to migrate, and Microsoft's page says it runs under the lock that keeps two copies of the
    // site from migrating at once. The site, "dotnet ef" and the full-stack tests attach it
    // here, so all three seed the same way.
    //
    // Both delegates are given: the async one is called by MigrateAsync and EnsureCreatedAsync,
    // and the tools call the other.
    public static class SeedingOptions
    {
        public static DbContextOptionsBuilder UseApplicationSeeding(this DbContextOptionsBuilder options)
        {
            return options
                .UseSeeding(ApplicationDbContextSeeder.Seed)
                .UseAsyncSeeding(ApplicationDbContextSeeder.SeedAsync);
        }
    }
}
