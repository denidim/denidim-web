namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Web.ViewModels;

    using Xunit;

    // The kinds of business as links, by the rule of when a kind has a page (SectorPageRule).
    public sealed class SectorsServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // Each comes with the slug its page's address ends in, in the kinds' own order.
        [Fact]
        public async Task TheKindsWithAPageAreListedInTheirOwnOrder()
        {
            Sector trades = Sector("Trades", order: 2);
            Sector shops = Sector("Shops", order: 1);

            await this.SaveAsync(
                Project("Plumber", sectors: new[] { trades }),
                Project("Wheel shop", sectors: new[] { shops }),
                Project("Electrician", sectors: new[] { trades }));

            IReadOnlyList<PageLinkViewModel> links = await this.LinksAsync();

            Assert.Equal(new[] { "Shops", "Trades" }, links.Select(x => x.Name));
            Assert.Equal(new[] { "shops", "trades" }, links.Select(x => x.Slug));
        }

        // A kind with nothing to show would be a page written only to be found. Every way a kind
        // can have nothing to show leaves it off the list: only a hidden example, only a deleted
        // one, or none at all.
        [Fact]
        public async Task AKindWithNoExampleShownHasNoPage()
        {
            Sector trades = Sector("Trades", order: 1);
            Sector salons = Sector("Salons", order: 2);
            Sector shops = Sector("Shops", order: 3);
            Sector garages = Sector("Garages", order: 4);

            await this.SaveAsync(
                Project("Plumber", sectors: new[] { trades }),
                Project("Salon", visible: false, sectors: new[] { salons }),
                Project("Wheel shop", sectors: new[] { shops }));

            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Sectors.Add(garages);
                var repository = new EfDeletableEntityRepository<PortfolioProject>(context);
                repository.Delete(repository.All().Single(x => x.Name == "Wheel shop"));
                await repository.SaveChangesAsync();
            }

            IReadOnlyList<PageLinkViewModel> links = await this.LinksAsync();

            Assert.Equal(new[] { "Trades" }, links.Select(x => x.Name));
        }

        // A hidden kind answers "not found", and a kind with no lede has no page yet: a link to
        // either would lead nowhere.
        [Fact]
        public async Task AHiddenKindOrOneWithNoLedeHasNoPage()
        {
            Sector trades = Sector("Trades", order: 1);
            Sector hidden = Sector("Artists", order: 2, visible: false);
            Sector noLede = Sector("Shops", order: 3);
            noLede.Lede = null;
            Sector emptyLede = Sector("Salons", order: 4);
            emptyLede.Lede = string.Empty;

            await this.SaveAsync(Project("Everything", sectors: new[] { trades, hidden, noLede, emptyLede }));

            IReadOnlyList<PageLinkViewModel> links = await this.LinksAsync();

            Assert.Equal(new[] { "Trades" }, links.Select(x => x.Name));
        }

        // The line of kinds on the page of a service: the kinds it suits, and of those only the
        // ones that have a page, in their own order. A kind it suits with no example to show
        // would be a link to "not found".
        [Fact]
        public async Task AServiceListsTheKindsItSuitsThatHaveAPage()
        {
            Service website = Service("Website");
            Service shop = Service("Online shop");

            Sector trades = Sector("Trades", order: 2);
            Sector salons = Sector("Salons", order: 1);
            Sector shops = Sector("Shops", order: 3);
            Sector artists = Sector("Artists", order: 4);

            trades.Services.Add(website);
            salons.Services.Add(website);
            shops.Services.Add(shop);
            artists.Services.Add(website);

            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Sectors.Add(artists);
                context.PortfolioProjects.AddRange(
                    Project("Plumber", sectors: new[] { trades }),
                    Project("Salon", sectors: new[] { salons }),
                    Project("Wheel shop", sectors: new[] { shops }));
                await context.SaveChangesAsync();
            }

            Assert.Equal(new[] { "Salons", "Trades" }, (await this.LinksForAsync("website")).Select(x => x.Name));
            Assert.Equal(new[] { "shops" }, (await this.LinksForAsync("online-shop")).Select(x => x.Slug));
            Assert.Empty(await this.LinksForAsync("no-such-service"));
        }

        // A kind with its page: shown, with a lede.
        private static Sector Sector(string name, int order, bool visible = true)
        {
            return new Sector
            {
                Slug = Slug(name),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                Lede = "Websites for " + name + ".",
                DisplayOrder = order,
                IsVisible = visible,
            };
        }

        private static PortfolioProject Project(string name, bool visible = true, Sector[] sectors = null)
        {
            var project = new PortfolioProject
            {
                Slug = Slug(name),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                DesktopImagePath = "/img/work/" + Slug(name) + "-desktop.webp",
                MobileImagePath = "/img/work/" + Slug(name) + "-phone.webp",
                IsExample = true,
                IsVisible = visible,
            };

            foreach (Sector sector in sectors ?? Array.Empty<Sector>())
            {
                project.Sectors.Add(sector);
            }

            return project;
        }

        private static Service Service(string name)
        {
            return new Service
            {
                Slug = Slug(name),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                Summary = name,
                Group = ServiceGroup.Built,
                Price = 100,
                IsVisible = true,
            };
        }

        private static string Slug(string name)
        {
            return name.ToLowerInvariant().Replace(' ', '-');
        }

        private async Task<IReadOnlyList<PageLinkViewModel>> LinksAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await new SectorsService(new EfDeletableEntityRepository<Sector>(context)).GetLinksAsync();
        }

        private async Task<IReadOnlyList<PageLinkViewModel>> LinksForAsync(string serviceSlug)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await new SectorsService(new EfDeletableEntityRepository<Sector>(context)).GetLinksForServiceAsync(serviceSlug);
        }

        // Saved through one context, so a kind shared by several examples is one row.
        private async Task SaveAsync(params PortfolioProject[] projects)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.PortfolioProjects.AddRange(projects);
            await context.SaveChangesAsync();
        }
    }
}
