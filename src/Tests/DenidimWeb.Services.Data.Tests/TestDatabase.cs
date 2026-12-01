namespace DenidimWeb.Services.Data.Tests
{
    using System;

    using DenidimWeb.Data;

    using Microsoft.Data.Sqlite;
    using Microsoft.EntityFrameworkCore;

    // A private database for one test class: Sqlite in memory, with the tables built from the
    // model. Sqlite and not the EF InMemory provider, because these tests are about what a real
    // relational database does with a query.
    //
    // A test writes through one context and reads back through a fresh one (NewContext), so it
    // checks what reached the database and not what the first context still remembers.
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

        public ApplicationDbContext NewContext()
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(this.connection)
                .Options;

            return new ApplicationDbContext(options);
        }

        public void Dispose()
        {
            this.connection.Dispose();
        }
    }
}
