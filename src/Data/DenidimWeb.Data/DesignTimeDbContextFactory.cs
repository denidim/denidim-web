namespace DenidimWeb.Data
{
    using DenidimWeb.Data.Seeding;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;

    // What "dotnet ef" uses to build the context when it writes or applies a migration. It reads
    // the same user secrets as the web project, so the developer's connection string is set once.
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        // Writing a migration needs to know the database is PostgreSQL, not to reach it. With no
        // connection string set, this one names no password and is enough for that.
        private const string NoDatabaseNeeded = "Host=localhost;Database=denidimweb";

        public ApplicationDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .AddUserSecrets("aspnet-DenidimWeb-74EE21BC-080A-471C-B84A-BC770FC22D5F")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = NoDatabaseNeeded;
            }

            var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
            builder.UseNpgsql(connectionString);

            // "dotnet ef database update" seeds the database as the site's start does.
            builder.UseApplicationSeeding();

            return new ApplicationDbContext(builder.Options);
        }
    }
}
