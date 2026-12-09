namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Seeding;

    using Microsoft.Data.Sqlite;
    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The seeding as EF runs it: attached to the database (UseApplicationSeeding) and called by
    // EnsureCreated and EnsureCreatedAsync. Migrate and MigrateAsync call the same two paths,
    // and run on PostgreSQL only. EF wraps the seeding in a transaction of its own here, so
    // these tests also show that the services' own transaction joins it and is not refused.
    public sealed class SeedingTests
    {
        // The site and the tools take the first path. A database created without the seeding
        // would have no services, and so no pages. A second run finds everything there.
        [Fact]
        public void EnsureCreatedFillsTheDatabaseOnceAndASecondRunAddsNothing()
        {
            using SqliteConnection connection = Open();

            using (ApplicationDbContext context = NewContext(connection))
            {
                context.Database.EnsureCreated();
            }

            using (ApplicationDbContext again = NewContext(connection))
            {
                again.Database.EnsureCreated();
            }

            using ApplicationDbContext after = NewContext(connection);
            List<string> rows = Rows(after);

            Assert.Equal(8, rows.Count(x => x.StartsWith("service ", StringComparison.Ordinal)));
            Assert.Equal(11, rows.Count(x => x.StartsWith("add-on ", StringComparison.Ordinal)));
            Assert.Equal(3, rows.Count(x => x.StartsWith("level ", StringComparison.Ordinal)));
            Assert.Equal(8, rows.Count(x => x.StartsWith("kind ", StringComparison.Ordinal)));
            Assert.Equal(1, rows.Count(x => x.StartsWith("place ", StringComparison.Ordinal)));
            Assert.Equal(7, rows.Count(x => x.StartsWith("example ", StringComparison.Ordinal)));
            Assert.Equal(19, rows.Count(x => x.StartsWith("faq ", StringComparison.Ordinal)));
            Assert.Equal(new[] { "role Administrator ADMINISTRATOR" }, rows.Where(x => x.StartsWith("role ", StringComparison.Ordinal)));
            Assert.Contains("service website-with-booking-and-quotes, page, before small-business-website, after bespoke-booking-system", rows);
            Assert.Contains("kind garages, page, starts website-with-booking-and-quotes, google-business-profile-setup,local-seo,small-business-website,website-with-booking-and-quotes", rows);
            Assert.Contains("place surrey, page, starts small-business-website", rows);
            Assert.Contains("example plumbing-handyman-surrey, page, place surrey, bespoke-booking-system, plumbers,tradesmen", rows);
            Assert.Contains("example zorie-immersive-studio, page, place -, small-business-website, consultancies, extra-page x6", rows);
        }

        // The two paths are written apart, so one could add what the other does not.
        [Fact]
        public async Task EnsureCreatedAsyncFillsTheDatabaseWithTheSameRows()
        {
            using SqliteConnection first = Open();
            using (ApplicationDbContext context = NewContext(first))
            {
                context.Database.EnsureCreated();
            }

            using SqliteConnection second = Open();
            using (ApplicationDbContext context = NewContext(second))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using ApplicationDbContext synchronous = NewContext(first);
            using ApplicationDbContext asynchronous = NewContext(second);

            Assert.NotEmpty(Rows(synchronous));
            Assert.Equal(Rows(synchronous), Rows(asynchronous));
        }

        // An in-memory database lives as long as its connection is open.
        private static SqliteConnection Open()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            return connection;
        }

        private static ApplicationDbContext NewContext(SqliteConnection connection)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>();
            options.UseSqlite(connection).UseApplicationSeeding();

            return new ApplicationDbContext(options.Options);
        }

        // Every seeded row by its key, with what it is tied to: one line a row, in a fixed order.
        private static List<string> Rows(ApplicationDbContext context)
        {
            IEnumerable<string> services = context.Services
                .IgnoreQueryFilters()
                .Include(x => x.StepBefore)
                .Include(x => x.StepAfter)
                .ToList()
                .Select(x => "service " + x.Slug
                    + (string.IsNullOrEmpty(x.Lede) ? ", no page" : ", page")
                    + ", before " + (x.StepBefore?.Slug ?? "-")
                    + ", after " + (x.StepAfter?.Slug ?? "-"));

            IEnumerable<string> addOns = context.AddOns
                .IgnoreQueryFilters()
                .Include(x => x.Services)
                .ToList()
                .Select(x => "add-on " + x.Code + " " + x.DisplayOrder + " " + Slugs(x.Services));

            IEnumerable<string> levels = context.SupportLevels
                .IgnoreQueryFilters()
                .Include(x => x.Services)
                .ToList()
                .Select(x => "level " + x.Code + " " + x.DisplayOrder + " " + Slugs(x.Services));

            IEnumerable<string> sectors = context.Sectors
                .IgnoreQueryFilters()
                .Include(x => x.StartService)
                .Include(x => x.Services)
                .ToList()
                .Select(x => "kind " + x.Slug
                    + (string.IsNullOrEmpty(x.Lede) ? ", no page" : ", page")
                    + ", starts " + (x.StartService?.Slug ?? "-")
                    + ", " + Slugs(x.Services));

            IEnumerable<string> places = context.Places
                .IgnoreQueryFilters()
                .Include(x => x.StartService)
                .ToList()
                .Select(x => "place " + x.Slug
                    + (string.IsNullOrEmpty(x.Lede) ? ", no page" : ", page")
                    + ", starts " + (x.StartService?.Slug ?? "-"));

            IEnumerable<string> projects = context.PortfolioProjects
                .IgnoreQueryFilters()
                .Include(x => x.Place)
                .Include(x => x.Services)
                .Include(x => x.Sectors)
                .Include(x => x.AddOns).ThenInclude(x => x.AddOn)
                .ToList()
                .Select(x => "example " + x.Slug
                    + (string.IsNullOrEmpty(x.Lede) ? ", no page" : ", page")
                    + ", place " + (x.Place?.Slug ?? "-")
                    + ", " + Slugs(x.Services)
                    + ", " + string.Join(",", x.Sectors.Select(sector => sector.Slug).OrderBy(slug => slug, StringComparer.Ordinal))
                    + string.Concat(x.AddOns.Select(pair => ", " + pair.AddOn.Code + " x" + pair.Count).OrderBy(pair => pair, StringComparer.Ordinal)));

            IEnumerable<string> faqs = context.Faqs
                .IgnoreQueryFilters()
                .Include(x => x.Service)
                .ToList()
                .Select(x => "faq " + x.Code + " " + x.DisplayOrder + ", " + (x.Service?.Slug ?? "-"));

            IEnumerable<string> roles = context.Roles
                .IgnoreQueryFilters()
                .ToList()
                .Select(x => "role " + x.Name + " " + x.NormalizedName);

            return services.Concat(addOns).Concat(levels).Concat(sectors).Concat(places).Concat(projects).Concat(faqs).Concat(roles)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();
        }

        private static string Slugs(IEnumerable<Service> services)
        {
            return string.Join(",", services.Select(x => x.Slug).OrderBy(x => x, StringComparer.Ordinal));
        }
    }
}
