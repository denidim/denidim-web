namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Services;

    using Xunit;

    public sealed class ServicesServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The links are what the footer of every page lists. A service that is hidden, deleted
        // or still without the words of its page has no page, so a link to it would lead a
        // visitor to "not found".
        [Fact]
        public async Task TheLinksAreTheServicesThatHaveAPageInTheirOrder()
        {
            await this.AddAsync(
                Service("Online shop", order: 3),
                Service("Hidden", order: 1, visible: false),
                Service("Website", order: 2),
                Service("Taken down", order: 0, deleted: true),
                Service("No words yet", order: 5, lede: null),
                Service("Local SEO", order: 7));

            using ApplicationDbContext fresh = this.database.NewContext();

            IReadOnlyList<PageLinkViewModel> links = await NewService(fresh).GetLinksAsync();

            Assert.Equal(new[] { "Website", "Online shop", "Local SEO" }, links.Select(x => x.Name));
            Assert.Equal(new[] { "website", "online-shop", "local-seo" }, links.Select(x => x.Slug));
        }

        [Fact]
        public async Task TheListHasTheServicesThatAreShownInTheirTwoGroups()
        {
            await this.AddAsync(
                Service("Local SEO", order: 7, group: ServiceGroup.Monthly),
                Service("Online shop", order: 3),
                Service("Hidden", order: 1, visible: false),
                Service("Website", order: 2),
                Service("Taken down", order: 0, deleted: true),
                Service("Support", order: 6, group: ServiceGroup.Monthly));

            using ApplicationDbContext fresh = this.database.NewContext();

            ServiceListViewModel list = await NewService(fresh).GetListAsync();

            Assert.Equal(new[] { "Website", "Online shop" }, list.Built.Select(x => x.Name));
            Assert.Equal(new[] { "Support", "Local SEO" }, list.Monthly.Select(x => x.Name));
        }

        // One service's line names another by its number ("Everything in 01, plus"), so the
        // numbers run through both groups and a hidden service leaves no gap in them.
        [Fact]
        public async Task ARowsNumberIsItsPlaceAmongTheServicesThatAreShown()
        {
            await this.AddAsync(
                Service("Website", order: 1),
                Service("Hidden", order: 2, visible: false),
                Service("Online shop", order: 3),
                Service("Support", order: 6, group: ServiceGroup.Monthly));

            using ApplicationDbContext fresh = this.database.NewContext();

            ServiceListViewModel list = await NewService(fresh).GetListAsync();

            Assert.Equal(new[] { "01", "02" }, list.Built.Select(x => x.Number));
            Assert.Equal(new[] { "03" }, list.Monthly.Select(x => x.Number));
        }

        [Fact]
        public async Task ARowCarriesTheLineUnderTheNameAndThePriceAsThePageWritesIt()
        {
            await this.AddAsync(
                Service("Website", order: 1, price: 750, priceFrom: true),
                Service("Business online", order: 5, price: 350),
                Service("Support", order: 6, group: ServiceGroup.Monthly, price: 35, priceFrom: true),
                Service("Local SEO", order: 7, group: ServiceGroup.Monthly, price: 240));

            using ApplicationDbContext fresh = this.database.NewContext();

            ServiceListViewModel list = await NewService(fresh).GetListAsync();

            ServiceRowViewModel website = list.Built[0];
            Assert.Equal("website", website.Slug);
            Assert.Equal("What Website gives.", website.Summary);
            Assert.Equal("from " + Pound + "750", website.Price);
            Assert.Null(website.PricePeriod);

            Assert.Equal(Pound + "350", list.Built[1].Price);

            Assert.Equal("from " + Pound + "35", list.Monthly[0].Price);
            Assert.Equal("a month", list.Monthly[0].PricePeriod);
            Assert.Equal(Pound + "240", list.Monthly[1].Price);
        }

        // "Moving up costs the difference": a customer who has a website and moves up to one
        // with booking pays the second price less the first, not the second in full.
        [Fact]
        public async Task ThePricesAPageNamesAreWorkedOutFromTheServicesOwnPrices()
        {
            await this.AddNamedAsync();

            using ApplicationDbContext fresh = this.database.NewContext();

            ServicePricesViewModel prices = await NewService(fresh).GetPricesAsync();

            Assert.Equal(Pound + "350", prices.BusinessOnline);
            Assert.Equal(Pound + "750", prices.Website);
            Assert.Equal(Pound + "250", prices.WebsiteInThree);
            Assert.Equal(Pound + "2,500", prices.WebsiteWithBooking);
            Assert.Equal(Pound + "3,000", prices.OnlineShop);
            Assert.Equal(Pound + "5,000", prices.CustomSystem);
            Assert.Equal(Pound + "1,750", prices.MoveUpToBooking);
            Assert.Equal(Pound + "2,250", prices.MoveUpToShop);
            Assert.Equal(Pound + "35", prices.Support);
            Assert.Equal(Pound + "240", prices.LocalSeo);
            Assert.Equal(Pound + "180", prices.SocialMedia);
        }

        // The reason the prices are worked out and not typed: one changed in the admin panel
        // changes in every sentence that names it or is worked out from it.
        [Fact]
        public async Task APriceThatIsChangedChangesEveryPriceWorkedOutFromIt()
        {
            await this.AddNamedAsync(named =>
            {
                named[ServiceSlugs.Website].Price = 900;
                named[ServiceSlugs.Support].Price = 40;
            });

            using ApplicationDbContext fresh = this.database.NewContext();

            ServicePricesViewModel prices = await NewService(fresh).GetPricesAsync();

            Assert.Equal(Pound + "900", prices.Website);
            Assert.Equal(Pound + "300", prices.WebsiteInThree);
            Assert.Equal(Pound + "1,600", prices.MoveUpToBooking);
            Assert.Equal(Pound + "2,100", prices.MoveUpToShop);
            Assert.Equal(Pound + "40", prices.Support);
        }

        // A page's sentence cannot leave its price out. If hiding a service took its price
        // away, the home page would fail for every visitor the moment a service was hidden.
        [Fact]
        public async Task ThePricesAreReadFromAServiceThatIsHiddenOrDeletedToo()
        {
            await this.AddNamedAsync(named =>
            {
                named[ServiceSlugs.WebsiteWithBooking].IsVisible = false;
                named[ServiceSlugs.Support].IsDeleted = true;
            });

            using ApplicationDbContext fresh = this.database.NewContext();

            ServicePricesViewModel prices = await NewService(fresh).GetPricesAsync();

            Assert.Equal(Pound + "1,750", prices.MoveUpToBooking);
            Assert.Equal(Pound + "35", prices.Support);
        }

        // The written description and the hour of extra work are prices of ours that not every
        // row holds. Where a row holds none the page has nothing to write, and is told so:
        // "£0" in a sentence would be a price nobody set.
        [Fact]
        public async Task ThePricesOfTheDescriptionAndOfAnHourAreTheOnesTheirRowsHold()
        {
            await this.AddNamedAsync(named =>
            {
                named[ServiceSlugs.CustomSystem].DescriptionPrice = 500;
            });

            using ApplicationDbContext fresh = this.database.NewContext();

            ServicePricesViewModel prices = await NewService(fresh).GetPricesAsync();

            Assert.Equal(Pound + "500", prices.Description);
            Assert.Null(prices.Hour);
        }

        // Said in words: left to the dictionary, the home page would fail with "the given key
        // was not present" and nothing about which service or why.
        [Fact]
        public async Task AServiceThatIsMissingIsNamedWhenItsPriceIsAskedFor()
        {
            await this.AddAsync(Service("Website", order: 1, price: 750, slug: ServiceSlugs.Website));

            using ApplicationDbContext fresh = this.database.NewContext();

            InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(() => NewService(fresh).GetPricesAsync());

            Assert.Contains(ServiceSlugs.WebsiteWithBooking, error.Message);
        }

        private static ServicesService NewService(ApplicationDbContext context)
        {
            return new ServicesService(new EfDeletableEntityRepository<Service>(context));
        }

        private static Service Service(
            string name,
            int order,
            bool visible = true,
            bool deleted = false,
            ServiceGroup group = ServiceGroup.Built,
            int price = 100,
            bool priceFrom = false,
            string slug = null,
            string lede = "The first lines of its page.")
        {
            return new Service
            {
                Slug = slug ?? name.ToLowerInvariant().Replace(' ', '-'),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                Summary = "What " + name + " gives.",
                Lede = lede,
                Group = group,
                Price = price,
                IsPriceFrom = priceFrom,
                DisplayOrder = order,
                IsVisible = visible,
                IsDeleted = deleted,
            };
        }

        // The services a sentence names, with the prices the site starts with. A test changes
        // the ones it is about before they are saved.
        private async Task AddNamedAsync(Action<Dictionary<string, Service>> change = null)
        {
            Dictionary<string, Service> named = new[]
            {
                Service("Website", order: 1, price: 750, slug: ServiceSlugs.Website),
                Service("Booking", order: 2, price: 2500, slug: ServiceSlugs.WebsiteWithBooking),
                Service("Shop", order: 3, price: 3000, slug: ServiceSlugs.OnlineShop),
                Service("System", order: 4, price: 5000, slug: ServiceSlugs.CustomSystem),
                Service("Business online", order: 5, price: 350, slug: ServiceSlugs.BusinessOnline),
                Service("Support", order: 6, group: ServiceGroup.Monthly, price: 35, slug: ServiceSlugs.Support),
                Service("Local SEO", order: 7, group: ServiceGroup.Monthly, price: 240, slug: ServiceSlugs.LocalSeo),
                Service("Social media", order: 8, group: ServiceGroup.Monthly, price: 180, slug: ServiceSlugs.SocialMedia),
            }.ToDictionary(x => x.Slug);

            change?.Invoke(named);

            await this.AddAsync(named.Values.ToArray());
        }

        private async Task AddAsync(params Service[] services)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.Services.AddRange(services);
            await context.SaveChangesAsync();
        }
    }
}
