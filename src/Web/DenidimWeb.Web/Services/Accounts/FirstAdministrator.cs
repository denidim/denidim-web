namespace DenidimWeb.Web.Services.Accounts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    // Makes the administrator's account at the first start of a database that has none, from
    // two settings. A step of the start-up and not a seeder: a seeder gets the database and
    // nothing else, and an account needs Identity's own password rules and hasher, and the
    // settings. No address and no password is written in the code: this repository is public,
    // and a password that worked on any fresh copy of it would be a way in to every copy that
    // forgot to set its own.
    public class FirstAdministrator
    {
        public const string EmailKey = "Admin:SeedEmail";

        public const string PasswordKey = "Admin:SeedPassword";

        private readonly UserManager<ApplicationUser> users;
        private readonly IConfiguration configuration;
        private readonly IHostEnvironment environment;
        private readonly ILogger<FirstAdministrator> logger;

        public FirstAdministrator(UserManager<ApplicationUser> users, IConfiguration configuration, IHostEnvironment environment, ILogger<FirstAdministrator> logger)
        {
            this.users = users;
            this.configuration = configuration;
            this.environment = environment;
            this.logger = logger;
        }

        public async Task EnsureAsync()
        {
            // An administrator under any email means there is nothing to do. The login email can
            // be changed in the panel, so looking for the address of the setting would make a
            // second account at the first start after such a change. So the two settings are
            // read once in a database's life, and changing them later changes nothing.
            IList<ApplicationUser> administrators = await this.users.GetUsersInRoleAsync(GlobalConstants.AdministratorRoleName);
            if (administrators.Count > 0)
            {
                return;
            }

            var email = this.configuration[EmailKey]?.Trim();
            var password = this.configuration[PasswordKey];
            string missing = null;
            if (string.IsNullOrWhiteSpace(email))
            {
                missing = EmailKey;
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                missing = PasswordKey;
            }

            if (missing != null)
            {
                // On a server a panel nobody can sign in to is a mistake, and the start is the
                // moment to say so. On a developer's machine the public pages are still worth
                // running, so it starts with no administrator and says how to make one.
                if (!this.environment.IsDevelopment())
                {
                    throw new InvalidOperationException(
                        $"The database has no administrator and {missing} is not set. Set it before the site starts; README.md says how.");
                }

                this.logger.LogWarning(
                    "The database has no administrator and {Setting} is not set, so nobody can sign in to the admin panel. README.md, \"The admin panel\", says how to make the account.",
                    missing);
                return;
            }

            var administrator = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
            };

            Succeed(await this.users.CreateAsync(administrator, password));
            Succeed(await this.users.AddToRoleAsync(administrator, GlobalConstants.AdministratorRoleName));
        }

        // A password or an address Identity refuses stops the site, with Identity's own words:
        // they say what to change in the setting.
        private static void Succeed(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "The administrator's account was not made. " + string.Join(" ", result.Errors.Select(error => error.Description)));
            }
        }
    }
}
