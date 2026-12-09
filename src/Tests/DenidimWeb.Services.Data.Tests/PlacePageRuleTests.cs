namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Places;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // When a place has a page: visible, a lede, and at least one piece of real local proof.
    public sealed class PlacePageRuleTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task OnlyPlacesWithLedeVisibilityAndLocalProofHaveAPage()
        {
            Place withProject = Place("surrey-project", visible: true, lede: "Web design in Surrey.");
            withProject.PortfolioProjects.Add(Project("live-site", visible: true));

            Place withReview = Place("epsom-review", visible: true, lede: "Web design in Epsom.");
            withReview.Reviews.Add(Review(visible: true));

            Place withPoints = Place("woking-points", visible: true, lede: "Web design in Woking.", localPoints: "Local | Checked.");

            Place hidden = Place("hidden-place", visible: false, lede: "Hidden.", localPoints: "Local | Checked.");

            Place noLede = Place("no-lede", visible: true, lede: null, localPoints: "Local | Checked.");

            Place emptyProof = Place("empty-proof", visible: true, lede: "No proof yet.");
            emptyProof.PortfolioProjects.Add(Project("hidden-site", visible: false));
            emptyProof.Reviews.Add(Review(visible: false));

            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Places.AddRange(withProject, withReview, withPoints, hidden, noLede, emptyProof);
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            List<string> slugs = await fresh.Places
                .Where(PlacePageRule.HasPage)
                .OrderBy(x => x.Slug)
                .Select(x => x.Slug)
                .ToListAsync();

            Assert.Equal(new[] { "epsom-review", "surrey-project", "woking-points" }, slugs);
        }

        private static Place Place(string slug, bool visible, string lede, string localPoints = null)
        {
            return new Place
            {
                Slug = slug,
                Name = slug,
                MetaTitle = slug,
                MetaDescription = slug,
                Heading = slug,
                Lede = lede,
                LocalPoints = localPoints,
                IsVisible = visible,
            };
        }

        private static PortfolioProject Project(string slug, bool visible)
        {
            return new PortfolioProject
            {
                Slug = slug,
                Name = slug,
                MetaTitle = slug,
                MetaDescription = slug,
                Heading = slug,
                DesktopImagePath = "/img/work/" + slug + "-desktop.webp",
                MobileImagePath = "/img/work/" + slug + "-phone.webp",
                IsVisible = visible,
            };
        }

        private static Review Review(bool visible)
        {
            return new Review
            {
                AuthorName = "Alex Smith",
                Town = "Epsom",
                Job = "Website",
                Text = "Fast and clear.",
                GivenOn = new DateOnly(2026, 12, 1),
                IsVisible = visible,
            };
        }
    }
}
