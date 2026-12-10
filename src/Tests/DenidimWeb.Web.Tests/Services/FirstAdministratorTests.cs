namespace DenidimWeb.Web.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.Services.Accounts;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging.Abstractions;

    using Xunit;

    // The administrator's account, made at the first start of a database from two settings.
    // Each test boots a site of its own: each needs a database that has never had an
    // administrator, and a host made from another one would share its database.
    public class FirstAdministratorTests
    {
        private const string OtherEmail = "someone.else@example.com";

        [Fact]
        public async Task TheFirstStartMakesTheAdministratorFromTheTwoSettings()
        {
            using var server = new SqliteWebApplicationFactory();
            using IServiceScope scope = server.Services.CreateScope();
            UserManager<ApplicationUser> users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            ApplicationUser administrator = Assert.Single(await users.GetUsersInRoleAsync(GlobalConstants.AdministratorRoleName));
            Assert.Equal(SqliteWebApplicationFactory.AdministratorEmail, administrator.Email);
            Assert.Equal(SqliteWebApplicationFactory.AdministratorEmail, administrator.UserName);
            Assert.True(administrator.EmailConfirmed);
            Assert.True(await users.CheckPasswordAsync(administrator, SqliteWebApplicationFactory.AdministratorPassword));
        }

        // The login email can be changed in the panel. A start that looked for the address of
        // the setting would find nobody under it after such a change, and make a second
        // administrator with the old password.
        [Fact]
        public async Task AStartThatFindsAnAdministratorUnderAnotherEmailMakesNone()
        {
            using var server = new SqliteWebApplicationFactory();
            using IServiceScope scope = server.Services.CreateScope();
            IServiceProvider services = scope.ServiceProvider;
            UserManager<ApplicationUser> users = services.GetRequiredService<UserManager<ApplicationUser>>();
            IConfiguration otherSettings = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    [FirstAdministrator.EmailKey] = OtherEmail,
                    [FirstAdministrator.PasswordKey] = "another password for the tests",
                })
                .Build();

            var start = new FirstAdministrator(users, otherSettings, services.GetRequiredService<IHostEnvironment>(), NullLogger<FirstAdministrator>.Instance);
            await start.EnsureAsync();

            ApplicationUser administrator = Assert.Single(await users.GetUsersInRoleAsync(GlobalConstants.AdministratorRoleName));
            Assert.Equal(SqliteWebApplicationFactory.AdministratorEmail, administrator.Email);
            Assert.Null(await users.FindByEmailAsync(OtherEmail));
        }

        // On a server a panel nobody can sign in to is a mistake that would otherwise be found
        // only when somebody tried. The message names the setting, so it says what to set.
        [Theory]
        [InlineData(FirstAdministrator.EmailKey)]
        [InlineData(FirstAdministrator.PasswordKey)]
        public void OutsideDevelopmentAMissingSettingStopsTheSiteAndNamesIt(string missing)
        {
            using var factory = new SqliteWebApplicationFactory();
            using WebApplicationFactory<Program> server = WithSettings(factory, Environments.Staging, missing, string.Empty);

            Exception error = Assert.ThrowsAny<Exception>(() => server.CreateClient());

            Assert.Contains(missing, error.GetBaseException().Message);
        }

        // On a developer's machine the public pages are still worth running without the panel.
        [Fact]
        public async Task InDevelopmentAMissingSettingStartsTheSiteWithNoAdministrator()
        {
            using var factory = new SqliteWebApplicationFactory();
            using WebApplicationFactory<Program> server = WithSettings(factory, Environments.Development, FirstAdministrator.PasswordKey, string.Empty);

            HttpResponseMessage home = await server.CreateClient().GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, home.StatusCode);
            using IServiceScope scope = server.Services.CreateScope();
            UserManager<ApplicationUser> users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            Assert.Empty(await users.GetUsersInRoleAsync(GlobalConstants.AdministratorRoleName));
        }

        // A password Identity refuses would leave a site whose panel nobody can sign in to. The
        // start stops, with Identity's own words, which say what is wrong with the setting.
        [Fact]
        public void APasswordIdentityRefusesStopsTheSiteWithIdentitysWords()
        {
            using var factory = new SqliteWebApplicationFactory();
            using WebApplicationFactory<Program> server = WithSettings(factory, Environments.Development, FirstAdministrator.PasswordKey, "too short");

            Exception error = Assert.ThrowsAny<Exception>(() => server.CreateClient());

            Assert.Contains("at least " + GlobalConstants.PasswordMinimumLength + " characters", error.GetBaseException().Message);
        }

        private static WebApplicationFactory<Program> WithSettings(SqliteWebApplicationFactory factory, string environment, string key, string value)
        {
            return factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(environment);
                builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string> { [key] = value }));
            });
        }
    }
}
