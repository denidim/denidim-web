namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Enquiries;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The model of the page of the free homepage concept, over the services as the site starts
    // with them.
    public sealed class ConceptPageServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The page opens with an empty form and no thanks. Its title is the search it is written
        // on. Its description is what a search result shows under the title, so it has to fit:
        // about 155 characters are shown.
        [Fact]
        public async Task ThePageOpensWithAnEmptyFormAndADescriptionThatFits()
        {
            await this.SeedAsync();
            using ApplicationDbContext context = this.database.NewContext();

            ConceptPageViewModel model = await NewService(context).GetAsync(null, sent: false, problem: null);

            Assert.Equal("Free Website Mockup in 24 Hours, Before You Pay", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 160);
            Assert.NotNull(model.Form);
            Assert.False(model.Sent);
            Assert.Null(model.Problem);
            Assert.Equal(9, model.HeardAboutChoices.Count);
            Assert.DoesNotContain(model.HeardAboutChoices, x => x.Chosen);
        }

        // The page says what a finished website costs, above the form, in "How it goes" and in
        // its description, so all three follow the price in the database.
        [Fact]
        public async Task ThePriceOfAWebsiteIsThePriceOfToday()
        {
            await this.SeedAsync();
            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 850;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            ConceptPageViewModel model = await NewService(fresh).GetAsync(null, sent: false, problem: null);

            Assert.Equal(Pound + "850", model.WebsitePrice);
            Assert.EndsWith("A finished website is from " + Pound + "850, paid once.", model.MetaDescription);
        }

        // A form that comes back keeps what was typed, the answer it was sent with, and the
        // reason it was stopped.
        [Fact]
        public async Task AFormThatComesBackKeepsWhatWasTypedAndSaysWhatStoppedIt()
        {
            await this.SeedAsync();
            using ApplicationDbContext context = this.database.NewContext();
            var form = new ConceptInputModel { BusinessName = "Bluebell Plumbing", HeardAbout = "GoogleMaps" };

            ConceptPageViewModel model = await NewService(context).GetAsync(form, sent: false, problem: "Stopped.");

            Assert.Same(form, model.Form);
            Assert.Equal("Stopped.", model.Problem);
            Assert.Equal("GoogleMaps", model.HeardAboutChoices.Single(x => x.Chosen).Word);
        }

        private static ConceptPageService NewService(ApplicationDbContext context)
        {
            return new ConceptPageService(new ServicesService(new EfDeletableEntityRepository<Service>(context)));
        }

        // One start of the site: the services, which hold the prices.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
