namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Seo;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Seo;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The pages kept in the database that the sitemap lists, over the data the site starts with.
    public sealed class SitemapServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // A page of each kind the site starts with is listed by its slug. There is no review
        // yet, so the page of reviews is not.
        [Fact]
        public async Task EveryKindOfPageKeptInTheDatabaseIsListed()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            SitemapViewModel model = await NewService(context).GetAsync();

            Assert.Contains(ServiceSlugs.CustomSystem, model.Services);
            Assert.Contains(SectorSlugs.Garages, model.Sectors);
            Assert.Contains("plumbing-handyman-surrey", model.Examples);
            Assert.Contains(PlaceSlugs.Surrey, model.Places);
            Assert.False(model.HasReviews);
        }

        // A service or a kind hidden in the admin panel answers "not found", so it goes from
        // the sitemap too. A review shown opens the page of reviews, so it joins.
        [Fact]
        public async Task AHiddenPageIsLeftOutAndTheReviewsJoinOnceOneIsShown()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service social = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.SocialMedia);
                social.IsVisible = false;

                Sector artists = await context.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Artists);
                artists.IsVisible = false;

                context.Reviews.Add(new Review
                {
                    AuthorName = "Sam Taylor",
                    Town = "Epsom",
                    Job = "Website",
                    Text = "Good work.",
                    GivenOn = new DateOnly(2026, 12, 1),
                    IsVisible = true,
                });

                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            SitemapViewModel model = await NewService(fresh).GetAsync();

            Assert.DoesNotContain(ServiceSlugs.SocialMedia, model.Services);
            Assert.Contains(ServiceSlugs.LocalSeo, model.Services);
            Assert.DoesNotContain(SectorSlugs.Artists, model.Sectors);
            Assert.Contains(SectorSlugs.Salons, model.Sectors);
            Assert.True(model.HasReviews);
        }

        private static SitemapService NewService(ApplicationDbContext context)
        {
            var places = new PlacesService(new EfDeletableEntityRepository<Place>(context));

            return new SitemapService(
                new ServicesService(new EfDeletableEntityRepository<Service>(context)),
                new SectorsService(new EfDeletableEntityRepository<Sector>(context)),
                new PortfolioService(
                    new EfDeletableEntityRepository<PortfolioProject>(context),
                    new EfDeletableEntityRepository<Sector>(context)),
                places,
                new ReviewsService(new EfRepository<Review>(context), places));
        }

        // One start of the site, as far as the sitemap needs: each seeder runs and what it added
        // is saved before the next, in the order the site runs them in.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            foreach (ISeeder seeder in new ISeeder[] { new ServicesSeeder(), new AddOnsSeeder(), new SectorsSeeder(), new PlacesSeeder(), new PortfolioProjectsSeeder() })
            {
                await seeder.SeedAsync(context);
                await context.SaveChangesAsync();
            }
        }
    }
}
