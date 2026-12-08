namespace DenidimWeb.Services.Data.Tests
{
    using DenidimWeb.Data;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The tests build their tables from the model and never run a migration, so a change to the
    // model with no migration would pass them all and fail on the server. This compares the
    // model with the last migration's picture of it.
    public class ModelMigrationsTests
    {
        // PostgreSQL, as the migrations are written for it. Nothing is opened: the comparison
        // needs the model and the migrations, not a database.
        [Fact]
        public void TheModelHasNoChangeThatNoMigrationMakes()
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseNpgsql("Host=localhost")
                .Options;

            using var context = new ApplicationDbContext(options);

            Assert.False(context.Database.HasPendingModelChanges());
        }
    }
}
