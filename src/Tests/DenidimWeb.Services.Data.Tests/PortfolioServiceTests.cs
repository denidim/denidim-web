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
    using DenidimWeb.Web.ViewModels;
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
        public async Task OnlyVisibleProjectsAreShownInTheirOrderAndThenByName()
        {
            await this.SaveAsync(
                Project("Garage B", order: 2),
                Project("Hidden", order: 0, visible: false),
                Project("Plumber", order: 1),
                Project("Garage A", order: 2));

            IReadOnlyList<PortfolioProjectViewModel> shown = await this.Service(out ApplicationDbContext context).GetVisibleAsync();
            context.Dispose();

            Assert.Equal(new[] { "Plumber", "Garage A", "Garage B" }, shown.Select(x => x.Name));
        }

        // One site can stand under several kinds of business, and is then shown under each.
        [Fact]
        public async Task AKindOfBusinessNamedShowsOnlyTheProjectsUnderIt()
        {
            Sector trades = Sector("Trades", order: 1);
            Sector plumbers = Sector("Plumbers", order: 2);
            Sector shops = Sector("Shops", order: 3);

            await this.SaveAsync(
                Project("Plumber", order: 1, sectors: new[] { trades, plumbers }),
                Project("Wheel shop", order: 2, sectors: new[] { shops }),
                Project("Electrician", order: 3, sectors: new[] { trades }));

            IPortfolioService service = this.Service(out ApplicationDbContext context);
            IReadOnlyList<PortfolioProjectViewModel> underTrades = await service.GetVisibleAsync(" trades ");
            IReadOnlyList<PortfolioProjectViewModel> underPlumbers = await service.GetVisibleAsync("plumbers");
            context.Dispose();

            Assert.Equal(new[] { "Plumber", "Electrician" }, underTrades.Select(x => x.Name));
            Assert.Equal(new[] { "Plumber" }, underPlumbers.Select(x => x.Name));
        }

        // Every value the page shows reaches it: the view model is filled in by hand, so a value
        // left out there would arrive empty.
        [Fact]
        public async Task AProjectReachesThePageWithEveryValue()
        {
            await this.SaveAsync(new PortfolioProject
            {
                Slug = "example-garage",
                Name = "Example Garage",
                MetaTitle = "Example Garage, a website for a garage",
                MetaDescription = "What was built for a garage.",
                Heading = "Example Garage",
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
            Assert.Equal("example-garage", project.Slug);
            Assert.Equal("Example Garage", project.Name);
            Assert.Equal("A site for a garage.", project.Summary);
            Assert.Equal("https://garage.example.com", project.Url);
            Assert.Equal("/images/portfolio/garage-desktop.webp", project.DesktopImagePath);
            Assert.Equal("/images/portfolio/garage-mobile.webp", project.MobileImagePath);
            Assert.True(project.IsConceptDemo);
        }

        [Fact]
        public async Task ADeletedProjectIsNotShown()
        {
            Sector trades = Sector("Trades", order: 1);
            Sector shops = Sector("Shops", order: 2);

            await this.SaveAsync(
                Project("Plumber", order: 1, sectors: new[] { trades }),
                Project("Wheel shop", order: 2, sectors: new[] { shops }));

            using (ApplicationDbContext context = this.database.NewContext())
            {
                var repository = new EfDeletableEntityRepository<PortfolioProject>(context);
                repository.Delete(repository.All().Single(x => x.Name == "Wheel shop"));
                await repository.SaveChangesAsync();
            }

            IPortfolioService service = this.Service(out ApplicationDbContext fresh);
            IReadOnlyList<PortfolioProjectViewModel> shown = await service.GetVisibleAsync();
            IReadOnlyList<PageLinkViewModel> sectors = await service.GetSectorsAsync();
            fresh.Dispose();

            Assert.Equal(new[] { "Plumber" }, shown.Select(x => x.Name));
            Assert.Equal(new[] { "Trades" }, sectors.Select(x => x.Name));
        }

        // A kind of business is offered only when choosing it would show something, and only
        // when its own page is shown. Each comes with the slug its page's address ends in.
        [Fact]
        public async Task TheKindsOfBusinessAreThoseWithSomethingToShowInTheirOwnOrder()
        {
            Sector trades = Sector("Trades", order: 2);
            Sector shops = Sector("Shops", order: 1);
            Sector salons = Sector("Salons", order: 3);
            Sector hidden = Sector("Artists", order: 4, visible: false);

            await this.SaveAsync(
                Project("Plumber", order: 1, sectors: new[] { trades }),
                Project("Salon", order: 2, visible: false, sectors: new[] { salons }),
                Project("Wheel shop", order: 3, sectors: new[] { shops }),
                Project("Painter", order: 4, sectors: new[] { hidden }),
                Project("Electrician", order: 5, sectors: new[] { trades }));

            IReadOnlyList<PageLinkViewModel> sectors = await this.Service(out ApplicationDbContext context).GetSectorsAsync();
            context.Dispose();

            Assert.Equal(new[] { "Shops", "Trades" }, sectors.Select(x => x.Name));
            Assert.Equal(new[] { "shops", "trades" }, sectors.Select(x => x.Slug));
        }

        private static Sector Sector(string name, int order, bool visible = true)
        {
            return new Sector
            {
                Slug = Slug(name),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                DisplayOrder = order,
                IsVisible = visible,
            };
        }

        private static PortfolioProject Project(string name, int order, bool visible = true, Sector[] sectors = null)
        {
            var project = new PortfolioProject
            {
                Slug = Slug(name),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                DesktopImagePath = "/images/portfolio/desktop.webp",
                MobileImagePath = "/images/portfolio/mobile.webp",
                DisplayOrder = order,
                IsVisible = visible,
            };

            foreach (Sector sector in sectors ?? Array.Empty<Sector>())
            {
                project.Sectors.Add(sector);
            }

            return project;
        }

        private static string Slug(string name)
        {
            return name.ToLowerInvariant().Replace(' ', '-');
        }

        private IPortfolioService Service(out ApplicationDbContext context)
        {
            context = this.database.NewContext();
            return new PortfolioService(
                new EfDeletableEntityRepository<PortfolioProject>(context),
                new EfDeletableEntityRepository<Sector>(context));
        }

        // Saved through one context, so a kind of business shared by several projects is one
        // row and not one for each project.
        private async Task SaveAsync(params PortfolioProject[] projects)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.PortfolioProjects.AddRange(projects);
            await context.SaveChangesAsync();
        }
    }
}
