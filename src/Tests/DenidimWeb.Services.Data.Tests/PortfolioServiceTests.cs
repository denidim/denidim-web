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
        public async Task OnlyVisibleExamplesAreShownInTheirOrderAndThenByName()
        {
            await this.SaveAsync(
                Project("Garage B", order: 2),
                Project("Hidden", order: 0, visible: false),
                Project("Plumber", order: 1),
                Project("Garage A", order: 2));

            IReadOnlyList<ExampleCardViewModel> shown = await this.Service(out ApplicationDbContext context).GetCardsAsync();
            context.Dispose();

            Assert.Equal(new[] { "Plumber", "Garage A", "Garage B" }, shown.Select(x => x.Name));
        }

        // One site can stand under several kinds of business, and is then shown under each.
        [Fact]
        public async Task AKindOfBusinessNamedShowsOnlyTheExamplesUnderIt()
        {
            Sector trades = Sector("Trades", order: 1);
            Sector plumbers = Sector("Plumbers", order: 2);
            Sector shops = Sector("Shops", order: 3);

            await this.SaveAsync(
                Project("Plumber", order: 1, sectors: new[] { trades, plumbers }),
                Project("Wheel shop", order: 2, sectors: new[] { shops }),
                Project("Electrician", order: 3, sectors: new[] { trades }));

            IPortfolioService service = this.Service(out ApplicationDbContext context);
            IReadOnlyList<ExampleCardViewModel> underTrades = await service.GetCardsForSectorAsync(" trades ");
            IReadOnlyList<ExampleCardViewModel> underPlumbers = await service.GetCardsForSectorAsync("plumbers");
            IReadOnlyList<ExampleCardViewModel> underNothing = await service.GetCardsForSectorAsync("no-such-kind");
            context.Dispose();

            Assert.Equal(new[] { "Plumber", "Electrician" }, underTrades.Select(x => x.Name));
            Assert.Equal(new[] { "Plumber" }, underPlumbers.Select(x => x.Name));
            Assert.Empty(underNothing);
        }

        // The page of a service shows the examples of that service and no other.
        [Fact]
        public async Task AServiceNamedShowsOnlyTheExamplesThatShowIt()
        {
            Service website = Service("Website", 750, isFrom: true);
            Service shop = Service("Online shop", 3000, isFrom: true);

            await this.SaveAsync(
                Project("Salon", order: 1, services: new[] { website }),
                Project("Wheel shop", order: 2, services: new[] { shop }),
                Project("Studio", order: 3, services: new[] { website }),
                Project("Hidden", order: 4, visible: false, services: new[] { website }));

            IReadOnlyList<ExampleCardViewModel> shown = await this.Service(out ApplicationDbContext context).GetCardsForServiceAsync("website");
            context.Dispose();

            Assert.Equal(new[] { "Salon", "Studio" }, shown.Select(x => x.Name));
        }

        // Every value the card shows reaches it: the view model is filled in by hand, so a value
        // left out there would arrive empty.
        [Fact]
        public async Task ACardReachesThePageWithEveryValue()
        {
            Sector garages = Sector("Garages", order: 1);
            PortfolioProject garage = Project("Example Garage", order: 1, services: new[] { Service("Website with booking", 2500, isFrom: true) }, sectors: new[] { garages });
            garage.Summary = "A site for a garage.";
            garage.TryThis = "Tap a light on the dashboard.";
            garage.Url = "https://garage.example.com";
            await this.SaveAsync(garage);

            IReadOnlyList<ExampleCardViewModel> shown = await this.Service(out ApplicationDbContext context).GetCardsAsync();
            context.Dispose();

            ExampleCardViewModel card = Assert.Single(shown);
            Assert.Equal("example-garage", card.Slug);
            Assert.Equal("Example Garage", card.Name);
            Assert.Equal("A site for a garage.", card.Summary);
            Assert.Equal("Tap a light on the dashboard.", card.TryThis);
            Assert.Equal("https://garage.example.com", card.Url);
            Assert.Equal("/img/work/example-garage-desktop.webp", card.DesktopImagePath);
            Assert.Equal("/img/work/example-garage-phone.webp", card.MobileImagePath);
            Assert.True(card.IsExample);
            Assert.Equal("Example", card.Label);
            Assert.Equal("Website with booking", card.Service.Name);
            Assert.Equal("website-with-booking", card.Service.Slug);
            Assert.Equal("from £2,500", card.Price);
            Assert.Equal("A site like this: from £2,500", card.PriceLine);
            Assert.Equal(new[] { "garages" }, card.Sectors.Select(x => x.Slug));
        }

        // A site built for a customer is not an example. Its card says it is in use, and its
        // price is a sentence of its own page, so the card has no price line. The price is
        // still worked out, for that sentence.
        [Fact]
        public async Task ASiteInDailyUseIsLabelledLiveAndHasNoPriceLine()
        {
            PortfolioProject live = Project("Plumber", order: 1, services: new[] { Service("Custom system", 5000, isFrom: true) });
            live.IsExample = false;
            await this.SaveAsync(live);

            ExampleCardViewModel card = Assert.Single(await this.Service(out ApplicationDbContext context).GetCardsAsync());
            context.Dispose();

            Assert.False(card.IsExample);
            Assert.Equal("Live · in daily use", card.Label);
            Assert.Equal("from £5,000", card.Price);
            Assert.Null(card.PriceLine);
        }

        // A site like Zorie: a website and six extra pages, both priced "from".
        [Fact]
        public async Task TheSumIsTheServiceAndEachAddOnTimesItsCount()
        {
            PortfolioProject studio = Project("Studio", order: 1, services: new[] { Service("Website", 750, isFrom: true) });
            studio.AddOns.Add(new PortfolioProjectAddOn { AddOn = AddOn("An extra page", 90, isFrom: true), Count = 6 });
            await this.SaveAsync(studio);

            ExampleCardViewModel card = Assert.Single(await this.Service(out ApplicationDbContext context).GetCardsAsync());
            context.Dispose();

            Assert.Equal("from £1,290", card.Price);
        }

        // "From" is said only when it is true: a fixed service with a fixed add-on is a fixed
        // sum, and one add-on priced "from" makes the whole sum "from".
        [Fact]
        public async Task TheSumIsFromOnlyWhenTheServiceOrAnAddOnIs()
        {
            PortfolioProject fixedSum = Project("Fixed", order: 1, services: new[] { Service("Business online", 350, isFrom: false) });
            fixedSum.AddOns.Add(new PortfolioProjectAddOn { AddOn = AddOn("Entering more products", 60, isFrom: false), Count = 2 });

            PortfolioProject fromSum = Project("From", order: 2, services: new[] { Service("Profile", 350, isFrom: false) });
            fromSum.AddOns.Add(new PortfolioProjectAddOn { AddOn = AddOn("Discount codes", 300, isFrom: true), Count = 1 });

            PortfolioProject plain = Project("Plain", order: 3, services: new[] { Service("Email set-up", 200, isFrom: false) });

            await this.SaveAsync(fixedSum, fromSum, plain);

            IReadOnlyList<ExampleCardViewModel> shown = await this.Service(out ApplicationDbContext context).GetCardsAsync();
            context.Dispose();

            Assert.Equal(new[] { "£470", "from £650", "£200" }, shown.Select(x => x.Price));
        }

        // A large site can show several services. It costs what the dearest built one costs:
        // the monthly support beside it is not the price of a site.
        [Fact]
        public async Task AnExampleWithSeveralServicesIsPricedByTheDearestThatIsBuilt()
        {
            Service support = Service("Monthly support", 35, isFrom: true);
            support.Group = ServiceGroup.Monthly;

            await this.SaveAsync(Project(
                "Plumber",
                order: 1,
                services: new[] { Service("Website", 750, isFrom: true), Service("Custom system", 5000, isFrom: true), support }));

            ExampleCardViewModel card = Assert.Single(await this.Service(out ApplicationDbContext context).GetCardsAsync());
            context.Dispose();

            Assert.Equal("Custom system", card.Service.Name);
            Assert.Equal("from £5,000", card.Price);
        }

        // With no service to be priced by, a card says nothing of a price rather than a wrong
        // one: a hidden service is not sold, and a monthly one is not the price of a site.
        [Fact]
        public async Task AnExampleWithNoBuiltServiceShownHasNoPrice()
        {
            Service hidden = Service("Website", 750, isFrom: true);
            hidden.IsVisible = false;
            Service social = Service("Social media", 180, isFrom: false);
            social.Group = ServiceGroup.Monthly;

            await this.SaveAsync(Project("Salon", order: 1, services: new[] { hidden, social }));

            ExampleCardViewModel card = Assert.Single(await this.Service(out ApplicationDbContext context).GetCardsAsync());
            context.Dispose();

            Assert.Null(card.Service);
            Assert.Null(card.Price);
            Assert.Null(card.PriceLine);
        }

        // A card links to the kinds it stands under. A kind that is hidden or has no page yet
        // would be a link to "not found", so it is left off.
        [Fact]
        public async Task ACardLinksOnlyTheKindsThatHaveAPage()
        {
            Sector trades = Sector("Trades", order: 2);
            Sector plumbers = Sector("Plumbers", order: 1);
            Sector hidden = Sector("Heating", order: 3, visible: false);
            Sector noPage = Sector("Bathrooms", order: 4);
            noPage.Lede = null;

            await this.SaveAsync(Project("Plumber", order: 1, sectors: new[] { trades, plumbers, hidden, noPage }));

            ExampleCardViewModel card = Assert.Single(await this.Service(out ApplicationDbContext context).GetCardsAsync());
            context.Dispose();

            Assert.Equal(new[] { "Plumbers", "Trades" }, card.Sectors.Select(x => x.Name));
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
            IReadOnlyList<ExampleCardViewModel> shown = await service.GetCardsAsync();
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

        // A service that is built and shown.
        private static Service Service(string name, decimal price, bool isFrom)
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
                Price = price,
                IsPriceFrom = isFrom,
                IsVisible = true,
            };
        }

        private static AddOn AddOn(string name, decimal price, bool isFrom)
        {
            return new AddOn
            {
                Name = name,
                Price = price,
                IsPriceFrom = isFrom,
                IsVisible = true,
            };
        }

        // An example, with its pictures named by its slug as the seeding names them.
        private static PortfolioProject Project(string name, int order, bool visible = true, Service[] services = null, Sector[] sectors = null)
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
                DisplayOrder = order,
                IsVisible = visible,
            };

            foreach (Service service in services ?? Array.Empty<Service>())
            {
                project.Services.Add(service);
            }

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

        // Saved through one context, so a kind of business or a service shared by several
        // examples is one row and not one for each example.
        private async Task SaveAsync(params PortfolioProject[] projects)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.PortfolioProjects.AddRange(projects);
            await context.SaveChangesAsync();
        }
    }
}
