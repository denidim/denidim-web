namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    // The roles of the admin panel. A role is known by its name, which is a constant of the
    // code. The seeding gets the database and nothing else, so the role's row is written here
    // and not through Identity's RoleManager: with its name, and with the name in the form
    // Identity finds a role by, made by Identity's own normaliser.
    internal class RolesSeeder : ISeeder
    {
        private static readonly ILookupNormalizer Normalizer = new UpperInvariantLookupNormalizer();

        public void Seed(ApplicationDbContext dbContext)
        {
            dbContext.Roles.AddRange(Missing(Taken(dbContext).ToList()));
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            dbContext.Roles.AddRange(Missing(await Taken(dbContext).ToListAsync(cancellationToken)));
        }

        // The roles whose name is not taken.
        internal static IEnumerable<ApplicationRole> Missing(ICollection<string> taken)
        {
            foreach (string name in new[] { GlobalConstants.AdministratorRoleName })
            {
                string normalized = Normalizer.NormalizeName(name);
                if (!taken.Contains(normalized))
                {
                    yield return new ApplicationRole(name) { NormalizedName = normalized };
                }
            }
        }

        // A deleted role counts as there.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.Roles.IgnoreQueryFilters().Select(x => x.NormalizedName);
        }
    }
}
