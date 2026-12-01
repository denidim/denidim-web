namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Xunit;

    public sealed class PortfolioServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task OnlyVisibleProjectsAreShownInTheirOrderAndThenByTitle()
        {
            await this.SaveAsync(
                Project("Garage B", "Automotive", order: 2),
                Project("Hidden", "Trades", order: 0, visible: false),
                Project("Plumber", "Trades", order: 1),
                Project("Garage A", "Automotive", order: 2));

            IReadOnlyList<PortfolioProjectViewModel> shown = await this.Service(out ApplicationDbContext context).GetVisibleAsync();
            context.Dispose();

            Assert.Equal(new[] { "Plumber", "Garage A", "Garage B" }, shown.Select(x => x.Title));
        }

        [Fact]
        public async Task ASectorNamedShowsOnlyThatSectorsProjects()
        {
            await this.SaveAsync(
                Project("Plumber", "Trades", order: 1),
                Project("Garage", "Automotive", order: 2),
                Project("Electrician", "Trades", order: 3));

            IReadOnlyList<PortfolioProjectViewModel> shown = await this.Service(out ApplicationDbContext context).GetVisibleAsync(" Trades ");
            context.Dispose();

            Assert.Equal(new[] { "Plumber", "Electrician" }, shown.Select(x => x.Title));
        }

        // Every value the page shows reaches it: the view model is filled in by hand, so a value
        // left out there would arrive empty.
        [Fact]
        public async Task AProjectReachesThePageWithEveryValue()
        {
            await this.SaveAsync(new PortfolioProject
            {
                Title = "Example Garage",
                Sector = "Automotive",
                Summary = "A site for a garage.",
                Url = "https://garage.example.com",
                DesktopImagePath = "/images/portfolio/garage-desktop.webp",
                MobileImagePath = "/images/portfolio/garage-mobile.webp",
                IsConceptDemo = true,
                DisplayOrder = 1,
                IsVisible = true,
            });

            IReadOnlyList<PortfolioProjectViewModel> shown = await this.Service(out ApplicationDbContext context).GetVisibleAsync();
            context.Dispose();

            PortfolioProjectViewModel project = Assert.Single(shown);
            Assert.True(project.Id > 0);
            Assert.Equal("Example Garage", project.Title);
            Assert.Equal("Automotive", project.Sector);
            Assert.Equal("A site for a garage.", project.Summary);
            Assert.Equal("https://garage.example.com", project.Url);
            Assert.Equal("/images/portfolio/garage-desktop.webp", project.DesktopImagePath);
            Assert.Equal("/images/portfolio/garage-mobile.webp", project.MobileImagePath);
            Assert.True(project.IsConceptDemo);
        }

        [Fact]
        public async Task ADeletedProjectIsNotShown()
        {
            await this.SaveAsync(Project("Plumber", "Trades", order: 1), Project("Garage", "Automotive", order: 2));

            using (ApplicationDbContext context = this.database.NewContext())
            {
                var repository = new EfDeletableEntityRepository<PortfolioProject>(context);
                repository.Delete(repository.All().Single(x => x.Title == "Garage"));
                await repository.SaveChangesAsync();
            }

            IPortfolioService service = this.Service(out ApplicationDbContext fresh);
            IReadOnlyList<PortfolioProjectViewModel> shown = await service.GetVisibleAsync();
            IReadOnlyList<string> sectors = await service.GetSectorsAsync();
            fresh.Dispose();

            Assert.Equal(new[] { "Plumber" }, shown.Select(x => x.Title));
            Assert.Equal(new[] { "Trades" }, sectors);
        }

        // The filter offers a sector only when choosing it would show something.
        [Fact]
        public async Task TheSectorsAreThoseWithSomethingToShowOnceEachInAlphabeticalOrder()
        {
            await this.SaveAsync(
                Project("Plumber", "Trades", order: 1),
                Project("Salon", "Salons", order: 2, visible: false),
                Project("Garage", "Automotive", order: 3),
                Project("Electrician", "Trades", order: 4));

            IReadOnlyList<string> sectors = await this.Service(out ApplicationDbContext context).GetSectorsAsync();
            context.Dispose();

            Assert.Equal(new[] { "Automotive", "Trades" }, sectors);
        }

        private static PortfolioProject Project(string title, string sector, int order, bool visible = true)
        {
            return new PortfolioProject
            {
                Title = title,
                Sector = sector,
                DesktopImagePath = "/images/portfolio/desktop.webp",
                MobileImagePath = "/images/portfolio/mobile.webp",
                DisplayOrder = order,
                IsVisible = visible,
            };
        }

        private IPortfolioService Service(out ApplicationDbContext context)
        {
            context = this.database.NewContext();
            return new PortfolioService(new EfDeletableEntityRepository<PortfolioProject>(context));
        }

        private async Task SaveAsync(params PortfolioProject[] projects)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.PortfolioProjects.AddRange(projects);
            await context.SaveChangesAsync();
        }
    }
}
