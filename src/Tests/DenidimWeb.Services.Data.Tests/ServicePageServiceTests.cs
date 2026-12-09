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
    using DenidimWeb.Services.Data.Faq;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Pricing;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The model of a service's page over the services, the add-ons, the levels of support and
    // the texts as the site starts with them.
    public sealed class ServicePageServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task ThePageHasTheServicesNumberItsPriceAndItsTexts()
        {
            await this.SeedAsync();

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal("02", page.Service.Number);
            Assert.Equal("08", page.Count);
            Assert.Equal("Website with booking and quotes", page.Service.Name);
            Assert.Equal("from " + Pound + "2,500", page.Service.Price);
            Assert.Equal("Website with booking and quotes.", page.Heading);
            Assert.StartsWith("Everything in a website, plus online booking", page.Lede);
            Assert.Equal("How your customer uses it.", page.ExampleHeading);
            Assert.Equal("an alloy wheel workshop", page.ExampleName);
            Assert.Equal(new[] { 1, 2, 3 }, page.ExampleSteps.Select(x => x.Number));
            Assert.Equal("The workshop gets an email and sees the booking in its panel.", page.ExampleSteps[2].Text);
            Assert.Equal("Website with booking and quotes from " + Pound + "2,500", page.Call.Label);
        }

        // The texts are kept with a mark where a price belongs. The page is where the mark
        // turns into the price, in the title a search result shows as much as in a sentence.
        [Fact]
        public async Task EveryPriceIsWrittenOverItsMark()
        {
            await this.SeedAsync();

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal("Website with Online Booking and a Quote Calculator from " + Pound + "2,500", page.MetaTitle);
            Assert.Contains("get a price online, from " + Pound + "2,500.", page.MetaDescription);

            Assert.Equal(new[] { "Price", "Time", "Support", "Moving up" }, page.Facts.Select(x => x.Label));
            Assert.Equal("from " + Pound + "2,500", page.Facts[0].Value);
            Assert.Equal("3 to 4 weeks", page.Facts[1].Value);
            Assert.Equal("Then " + Pound + "80 a month.", page.Facts[2].Note);
            Assert.Equal(Pound + "1,750", page.Facts[3].Value);
            Assert.Equal("From a " + Pound + "750 website, within 12 months.", page.Facts[3].Note);
            Assert.EndsWith("you pay only the difference, " + Pound + "1,750.", page.LadderNote);

            Assert.All(TextsOf(page), text => Assert.Empty(PriceMarks.In(text)));
        }

        // The reason for the marks: a price changed in the admin panel changes in every
        // sentence that names it or is worked out from it.
        [Fact]
        public async Task APriceThatIsChangedChangesInThePagesSentences()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 900;

                Service booking = await context.Services
                    .Include(x => x.SupportLevel)
                    .SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                booking.Price = 2600;
                booking.SupportLevel.Price = 90;

                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.EndsWith("Quote Calculator from " + Pound + "2,600", page.MetaTitle);
            Assert.Equal("Then " + Pound + "90 a month.", page.Facts[2].Note);
            Assert.Equal(Pound + "1,700", page.Facts[3].Value);
            Assert.Equal("From a " + Pound + "900 website, within 12 months.", page.Facts[3].Note);
            Assert.StartsWith("After that " + Pound + "90 a month", page.Included.Last().Text);
        }

        [Fact]
        public async Task WhatIsInItIsReadAPointToALineWithItsChoicesAndItsLink()
        {
            await this.SeedAsync();

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal(
                new[]
                {
                    "Everything in a website",
                    "Up to 15 pages",
                    "Booking or a quote calculator",
                    "A panel for the owner",
                    "Two months of hosting and support",
                },
                page.Included.Select(x => x.Title));

            // The first point stands for a whole other service, so it leads to that service.
            Assert.Equal(ServiceSlugs.Website, page.Included[0].LinkSlug);
            Assert.Equal("01", page.Included[0].LinkNumber);
            Assert.Null(page.Included[1].LinkSlug);

            ServicePointViewModel either = page.Included[2];
            Assert.Equal("One of the two is in the price.", either.Text);
            Assert.Equal(new[] { "Either", "Or" }, either.Choices.Select(x => x.Label));
            Assert.Equal(new[] { "Booking", "A quote calculator" }, either.Choices.Select(x => x.Title));
            Assert.StartsWith("The customer answers 3 to 5 questions", either.Choices[1].Text);
            Assert.Empty(page.Included[3].Choices);
        }

        // A service that is a different job every time shows a few jobs it could be. The sum
        // of each is part of its line: without it the page would give a visitor no idea of
        // the size of the bill.
        [Fact]
        public async Task TheExamplesAreReadAnExampleToALineEachWithItsSum()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service booking = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                booking.Examples = "A firm of four | One program in place of the spreadsheets. | {price} to " + Pound + "8,000\nA workshop | A board of the day's jobs.";
                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal(new[] { "A firm of four", "A workshop" }, page.Examples.Select(x => x.Name));
            Assert.Equal("One program in place of the spreadsheets.", page.Examples[0].Text);
            Assert.Equal("from " + Pound + "2,500 to " + Pound + "8,000", page.Examples[0].Price);
            Assert.Null(page.Examples[1].Price);
        }

        // The written description is a price of ours, so a step names it by its mark and the
        // page writes there what the service's row holds.
        [Fact]
        public async Task TheStepsOfHowItIsSoldAreReadAStepToALineWithThePriceOfTheDescription()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service booking = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                booking.DescriptionPrice = 400;
                booking.Process = "A written description | It costs {description}.\nA fixed price | In writing.";
                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal(new[] { "A written description", "A fixed price" }, page.Process.Select(x => x.Title));
            Assert.Equal("It costs " + Pound + "400.", page.Process[0].Text);
        }

        // The levels have rows and prices of their own. The page of the monthly support reads
        // them from there, so a price changed on a level changes on that page, and a level
        // taken away is no longer offered.
        [Fact]
        public async Task ThePageOfTheMonthlySupportListsTheLevelsThatAreThereEachWithItsPrice()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service support = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Support);
                support.Lede = "Support.";
                support.Included = "Extra work | {hour} an hour.";

                List<SupportLevel> levels = await context.SupportLevels.OrderBy(x => x.DisplayOrder).ToListAsync();
                levels[0].Price = 40;
                levels[1].Includes = null;
                levels[2].IsDeleted = true;
                levels[2].DeletedOn = DateTime.UtcNow;

                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.Support);

            Assert.Equal(new[] { "A small website", "A website with booking or a shop" }, page.SupportLevels.Select(x => x.Name));
            Assert.Equal(new[] { Pound + "40", Pound + "80" }, page.SupportLevels.Select(x => x.Price));
            Assert.All(page.SupportLevels, x => Assert.Equal("a month", x.PricePeriod));
            Assert.StartsWith("Hosting, the security certificate", page.SupportLevels[0].Includes);
            Assert.Null(page.SupportLevels[1].Includes);

            // An hour of extra work is a price of ours too, kept in the service's row.
            Assert.Equal(Pound + "60 an hour.", page.Included[0].Text);

            // No other service's page lists the levels.
            Assert.Empty((await this.GetAsync(ServiceSlugs.WebsiteWithBooking)).SupportLevels);
        }

        // An add-on that is hidden is not sold, so the page must not offer it.
        [Fact]
        public async Task TheAddOnsAreTheOnesOfTheServiceThatAreShownEachWithItsPrice()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                AddOn invoices = await context.AddOns.SingleAsync(x => x.Name == "Invoices as PDF, sent by email");
                invoices.IsVisible = false;

                AddOn calendars = await context.AddOns.SingleAsync(x => x.Name.StartsWith("A separate calendar"));
                calendars.IsPriceFrom = false;
                calendars.PriceNote = "for each calendar";

                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal(
                new[]
                {
                    "An extra page",
                    "Card payment at booking, for example a " + Pound + "50 deposit",
                    "A separate calendar for each member of staff, up to 5",
                    "A reminder by email for any service that comes round again, for example an MOT or a boiler service",
                    "Customer accounts with a password",
                    "A link to another program (accounting, stock, eBay)",
                },
                page.AddOns.Select(x => x.Name));
            Assert.Equal("from " + Pound + "90", page.AddOns[0].Price);
            Assert.Equal(Pound + "400 for each calendar", page.AddOns[2].Price);
            Assert.True(page.HasNotIncluded);
        }

        [Fact]
        public async Task TheLadderHasTheStepBeforeAndTheStepAfter()
        {
            await this.SeedAsync();

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.True(page.HasLadder);
            Assert.Equal("01", page.StepBefore.Number);
            Assert.Equal(ServiceSlugs.Website, page.StepBefore.Slug);
            Assert.Equal("from " + Pound + "750", page.StepBefore.Price);

            // The online shop stands between the two in the list, and is not a step of this
            // ladder.
            Assert.Equal("04", page.StepAfter.Number);
            Assert.Equal(ServiceSlugs.CustomSystem, page.StepAfter.Slug);
        }

        // A service leads to the example sites that show it, in the order of every list, and
        // to the kinds of business it suits. A service no example shows still leads to its
        // kinds: the link from each kind's page back to it runs both ways.
        [Fact]
        public async Task ThePageHasTheExamplesOfTheServiceAndTheKindsItSuits()
        {
            await this.SeedAsync();

            ServicePageViewModel booking = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal(new[] { "three-ramps-garage", "brightpile-carpet-cleaning" }, booking.Cards.Select(x => x.Slug));
            Assert.Equal(
                new[] { SectorSlugs.Tradesmen, SectorSlugs.Plumbers, SectorSlugs.Garages, SectorSlugs.CarpetCleaners, SectorSlugs.Salons },
                booking.Sectors.Select(x => x.Slug));
            Assert.True(booking.HasWork);

            ServicePageViewModel localSeo = await this.GetAsync(ServiceSlugs.LocalSeo);

            Assert.Empty(localSeo.Cards);
            Assert.Equal(
                new[] { SectorSlugs.Tradesmen, SectorSlugs.Plumbers, SectorSlugs.Garages, SectorSlugs.CarpetCleaners },
                localSeo.Sectors.Select(x => x.Slug));
            Assert.True(localSeo.HasWork);
        }

        // An example that is hidden is not shown, and a kind left with no example to show has no
        // page, so the service no longer leads to either.
        [Fact]
        public async Task AHiddenExampleAndAKindLeftWithoutOneAreLeftOff()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                PortfolioProject garage = await context.PortfolioProjects.SingleAsync(x => x.Slug == "three-ramps-garage");
                garage.IsVisible = false;
                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Equal(new[] { "brightpile-carpet-cleaning" }, page.Cards.Select(x => x.Slug));
            Assert.DoesNotContain(page.Sectors, x => x.Slug == SectorSlugs.Garages);
        }

        // A hidden service has no page for the ladder or a point to lead to. Its price is still
        // the one the sentences are worked out from: a page cannot leave a price out of a
        // sentence.
        [Fact]
        public async Task AStepThatIsHiddenIsLeftOffTheLadderAndItsPriceIsStillRead()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.IsVisible = false;
                await context.SaveChangesAsync();
            }

            ServicePageViewModel page = await this.GetAsync(ServiceSlugs.WebsiteWithBooking);

            Assert.Null(page.StepBefore);
            Assert.NotNull(page.StepAfter);
            Assert.Null(page.Included[0].LinkSlug);
            Assert.Equal("01", page.Service.Number);
            Assert.Equal(Pound + "1,750", page.Facts[3].Value);
        }

        // "Not found" is the answer for an address with nothing behind it. A service whose
        // texts are not written yet would otherwise open as a page with a heading and nothing
        // under it.
        [Fact]
        public async Task ThereIsNoPageForAServiceThatIsUnknownHiddenDeletedOrHasNoTextYet()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                Service booking = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                Service shop = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.OnlineShop);
                Service system = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.CustomSystem);

                // The one with no text: its lede is taken away here, whatever the seeder wrote.
                website.Lede = null;

                // Each of the other two is given a text, so that what hides it is the one thing
                // under test.
                shop.Lede = "A shop.";
                shop.IsVisible = false;
                system.Lede = "A system.";
                system.IsDeleted = true;
                system.DeletedOn = DateTime.UtcNow;
                booking.StepAfterId = null;

                await context.SaveChangesAsync();
            }

            Assert.Null(await this.GetAsync("no-such-service"));
            Assert.Null(await this.GetAsync(ServiceSlugs.Website));
            Assert.Null(await this.GetAsync(ServiceSlugs.OnlineShop));
            Assert.Null(await this.GetAsync(ServiceSlugs.CustomSystem));
            Assert.NotNull(await this.GetAsync(ServiceSlugs.WebsiteWithBooking));
        }

        [Fact]
        public async Task ThePageCarriesTheQuestionsAboutItsServiceWithPricesFilled()
        {
            await this.SeedAsync();

            ServicePageViewModel customSystem = await this.GetAsync(ServiceSlugs.CustomSystem);

            Assert.Single(customSystem.Faqs);
            Assert.Contains(Pound + "500", customSystem.Faqs[0].Answer);
            Assert.Empty(PriceMarks.In(customSystem.Faqs[0].Answer));
        }

        // Every text of a page that a price may be written into.
        private static IEnumerable<string> TextsOf(ServicePageViewModel page)
        {
            return new[] { page.MetaTitle, page.MetaDescription, page.Lede, page.NotIncluded, page.LadderNote, page.Call.Label }
                .Concat(page.Facts.SelectMany(x => new[] { x.Label, x.Value, x.Note }))
                .Concat(page.ExampleSteps.Select(x => x.Text))
                .Concat(page.Examples.SelectMany(x => new[] { x.Name, x.Text, x.Price }))
                .Concat(page.Process.SelectMany(x => new[] { x.Title, x.Text }))
                .Concat(page.SupportLevels.SelectMany(x => new[] { x.Name, x.Includes }))
                .Concat(page.Included.SelectMany(x => new[] { x.Title, x.Text }))
                .Concat(page.Included.SelectMany(x => x.Choices).SelectMany(x => new[] { x.Title, x.Text }))
                .Concat(page.Faqs.SelectMany(x => new[] { x.Question, x.Answer }));
        }

        private async Task<ServicePageViewModel> GetAsync(string slug)
        {
            using ApplicationDbContext context = this.database.NewContext();

            var rows = new EfDeletableEntityRepository<Service>(context);
            var sectors = new EfDeletableEntityRepository<Sector>(context);
            var servicesService = new ServicesService(rows);
            var priceList = new PriceListService(
                new EfDeletableEntityRepository<SupportLevel>(context),
                new EfDeletableEntityRepository<AddOn>(context));
            var portfolio = new PortfolioService(new EfDeletableEntityRepository<PortfolioProject>(context), sectors);
            var faqs = new FaqsService(new EfDeletableEntityRepository<Faq>(context), servicesService);

            return await new ServicePageService(servicesService, priceList, portfolio, new SectorsService(sectors), faqs, rows).GetAsync(slug);
        }

        // One start of the site: each seeder runs and what it added is saved, in the order the
        // site runs them in.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            foreach (ISeeder seeder in new ISeeder[] { new ServicesSeeder(), new AddOnsSeeder(), new SupportLevelsSeeder(), new SectorsSeeder(), new PortfolioProjectsSeeder(), new FaqsSeeder() })
            {
                await seeder.SeedAsync(context);
                await context.SaveChangesAsync();
            }
        }
    }
}
