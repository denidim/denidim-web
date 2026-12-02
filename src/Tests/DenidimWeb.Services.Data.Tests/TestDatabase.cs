namespace DenidimWeb.Services.Data.Tests
{
    using System;

    using DenidimWeb.Data;

    using Microsoft.Data.Sqlite;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Diagnostics;

    // A private database for one test class: Sqlite in memory, with the tables built from the
    // model. Sqlite and not the EF InMemory provider, because these tests are about what a real
    // relational database does with a query.
    //
    // A test writes through one context and reads back through a fresh one (NewContext), so it
    // checks what reached the database and not what the first context still remembers.
    //
    // The seeding is not attached: the database starts empty, and a test calls the seeders it
    // needs by hand. The seeding as EF runs it is tested on its own (SeedingTests).
    internal sealed class TestDatabase : IDisposable
    {
        // Held open for the lifetime of the test class: an in-memory database exists only as
        // long as a connection to it is open.
        private readonly SqliteConnection connection = new SqliteConnection("DataSource=:memory:");

        public TestDatabase()
        {
            this.connection.Open();

            using ApplicationDbContext context = this.NewContext();
            context.Database.EnsureCreated();
        }

        // An interceptor lets a test step into a save, for example to make one fail.
        public ApplicationDbContext NewContext(params IInterceptor[] interceptors)
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(this.connection)
                .AddInterceptors(interceptors)
                .Options;

            return new ApplicationDbContext(options);
        }

        public void Dispose()
        {
            this.connection.Dispose();
        }
    }
}
