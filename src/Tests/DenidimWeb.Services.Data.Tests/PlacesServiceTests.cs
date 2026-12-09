namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Web.ViewModels;

    using Xunit;

    public sealed class PlacesServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task GetLinksReturnsVisiblePlacesWithProofInDisplayOrder()
        {
            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Places.AddRange(
                    new Place
                    {
                        Slug = "woking",
                        Name = "Woking",
                        MetaTitle = "Woking",
                        MetaDescription = "Woking",
                        Heading = "Woking",
                        Lede = "Web design in Woking.",
                        LocalPoints = "Local | Checked.",
                        DisplayOrder = 2,
                        IsVisible = true,
                    },
                    new Place
                    {
                        Slug = "epsom",
                        Name = "Epsom",
                        MetaTitle = "Epsom",
                        MetaDescription = "Epsom",
                        Heading = "Epsom",
                        Lede = "Web design in Epsom.",
                        LocalPoints = null,
                        DisplayOrder = 1,
                        IsVisible = true,
                    });
                await context.SaveChangesAsync();
            }

            using (ApplicationDbContext fresh = this.database.NewContext())
            {
                IReadOnlyList<PageLinkViewModel> links = await new PlacesService(new EfDeletableEntityRepository<Place>(fresh)).GetLinksAsync();
                PageLinkViewModel only = Assert.Single(links);
                Assert.Equal("woking", only.Slug);
            }
        }

        [Fact]
        public async Task SeededSurreyHasALink()
        {
            using (ApplicationDbContext context = this.database.NewContext())
            {
                await new ServicesSeeder().SeedAsync(context);
                await context.SaveChangesAsync();
                await new PlacesSeeder().SeedAsync(context);
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            IReadOnlyList<PageLinkViewModel> links = await new PlacesService(new EfDeletableEntityRepository<Place>(fresh)).GetLinksAsync();

            Assert.Equal(new[] { PlaceSlugs.Surrey }, links.Select(x => x.Slug));
        }
    }
}
