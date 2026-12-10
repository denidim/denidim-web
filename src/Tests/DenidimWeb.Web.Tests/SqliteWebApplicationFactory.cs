namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Messaging;
    using DenidimWeb.Web.Services.Accounts;
    using DenidimWeb.Web.Services.Forms;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.Data.Sqlite;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using Microsoft.Extensions.Hosting;

    /// <summary>
    /// Boots the real application against a private Sqlite in-memory database instead of whatever
    /// <c>ConnectionStrings:DefaultConnection</c> points at.
    /// <para>
    /// Without this the full-stack tests would migrate and seed the developer's own database on
    /// every run, and could not run at all on a machine with no PostgreSQL, the pipeline's
    /// included.
    /// </para>
    /// <para>
    /// Sqlite is deliberate rather than the EF InMemory provider: these tests send real queries
    /// through the whole stack, and InMemory silently ignores relational behaviour. Sqlite is
    /// still not PostgreSQL, so a new migration is also applied once to the real local database
    /// before it is committed (AGENTS.md, "Testing").
    /// </para>
    /// </summary>
    public class SqliteWebApplicationFactory : WebApplicationFactory<Program>
    {
        // Held open for the lifetime of the factory: a Sqlite in-memory database exists only as
        // long as at least one connection to it is open, so closing this would drop the tables
        // and the seeded data between requests.
        // The administrator every test host starts with, made from the two settings the way a
        // server's is. Invented for the tests: an address nobody has and a password of no real
        // copy of the site.
        public const string AdministratorEmail = "owner@example.com";

        public const string AdministratorPassword = "a password for the tests";

        private readonly SqliteConnection connection = new SqliteConnection("DataSource=:memory:");

        // What the site would have sent by email while the tests ran.
        public FakeEmailSender Emails { get; } = new FakeEmailSender();

        // A client signed in as the administrator, through the real sign-in form. It follows no
        // redirect, so a test sees where each answer sends it.
        public async Task<HttpClient> SignedInClientAsync()
        {
            HttpClient client = this.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.SignIn, new Dictionary<string, string>
            {
                ["Form.Email"] = AdministratorEmail,
                ["Form.Password"] = AdministratorPassword,
            });

            if (answer.StatusCode != HttpStatusCode.Redirect)
            {
                throw new InvalidOperationException("The tests' administrator could not sign in.");
            }

            return client;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Development on every machine, whatever ASPNETCORE_ENVIRONMENT happens to be set to
            // there: the form check allows "no keys" in Development only.
            builder.UseEnvironment(Environments.Development);

            // Development reads the developer's user secrets, and a Brevo key kept there would
            // make every form a test sends a real email. The fake sends nothing, whatever is set.
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender>();
                services.AddSingleton<IEmailSender>(this.Emails);
            });

            // A test sends a form the instant it has fetched it, which is exactly what the form
            // guard takes for a program, and a class of tests sends more forms in a second than
            // one visitor is allowed in ten minutes. So this host asks for no minimum time and
            // all but lifts the limit; the tests of the guard and of the limit put the real
            // values back. The administrator's two settings are set here too, so every host has
            // an account to sign in with, and none reads the developer's own from user secrets.
            builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string>
                {
                    [FormGuard.MinimumSecondsKey] = "0",
                    [RateLimits.FormPostsKey] = "100000",
                    [FirstAdministrator.EmailKey] = AdministratorEmail,
                    [FirstAdministrator.PasswordKey] = AdministratorPassword,
                }));

            builder.ConfigureServices(services =>
            {
                RemoveDbContextRegistrations(services);

                this.connection.Open();
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(this.connection).UseApplicationSeeding());
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.connection.Dispose();
            }

            base.Dispose(disposing);
        }

        private static void RemoveDbContextRegistrations(IServiceCollection services)
        {
            // Removing DbContextOptions<ApplicationDbContext> alone is the widely-cited recipe and
            // it is no longer sufficient. Since .NET 9, AddDbContext also registers an
            // IDbContextOptionsConfiguration<TContext> that *accumulates* rather than replaces, so
            // calling AddDbContext again applies UseNpgsql and UseSqlite to the same options
            // object and EF throws "Only a single database provider can be registered".
            //
            // Matching on the service type mentioning ApplicationDbContext catches all of them
            // without naming EF internals that may be renamed again. Identity's stores are generic
            // over ApplicationDbContext in their *implementation* type only - their service types
            // (IUserStore<ApplicationUser> and friends) do not match, so they survive.
            var doomed = services
                .Where(descriptor =>
                    descriptor.ServiceType == typeof(DbContextOptions) ||
                    descriptor.ServiceType.FullName?.Contains(nameof(ApplicationDbContext), StringComparison.Ordinal) == true)
                .ToList();

            foreach (var descriptor in doomed)
            {
                services.Remove(descriptor);
            }
        }
    }
}
