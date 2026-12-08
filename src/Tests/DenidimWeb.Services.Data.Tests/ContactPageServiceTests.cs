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

    // The model of the contact page, over the services as the site starts with them.
    public sealed class ContactPageServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The page opens with an empty form and no thanks. Its description is what a search
        // result shows under the title, so it has to fit: about 155 characters are shown.
        [Fact]
        public async Task ThePageOpensWithAnEmptyFormAndADescriptionThatFits()
        {
            await this.SeedAsync();
            using ApplicationDbContext context = this.database.NewContext();

            ContactPageViewModel model = await NewService(context).GetAsync(null, sent: false, problem: null);

            Assert.Equal("Contact", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 160);
            Assert.NotNull(model.Form);
            Assert.False(model.Sent);
            Assert.Null(model.Problem);
            Assert.Equal(9, model.HeardAboutChoices.Count);
            Assert.DoesNotContain(model.HeardAboutChoices, x => x.Chosen);
        }

        // The call at the end names the price of a website, so it follows the price in the
        // database.
        [Fact]
        public async Task TheCallNamesThePriceOfAWebsiteOfToday()
        {
            await this.SeedAsync();
            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 850;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            ContactPageViewModel model = await NewService(fresh).GetAsync(null, sent: false, problem: null);

            Assert.Equal("Websites from " + Pound + "850", model.Call.Label);
        }

        // A form that comes back keeps what was typed, the answer it was sent with, and the
        // reason it was stopped.
        [Fact]
        public async Task AFormThatComesBackKeepsWhatWasTypedAndSaysWhatStoppedIt()
        {
            await this.SeedAsync();
            using ApplicationDbContext context = this.database.NewContext();
            var form = new ContactInputModel { Name = "Sam Taylor", HeardAbout = "LinkedIn" };

            ContactPageViewModel model = await NewService(context).GetAsync(form, sent: false, problem: "Stopped.");

            Assert.Same(form, model.Form);
            Assert.Equal("Stopped.", model.Problem);
            Assert.Equal("LinkedIn", model.HeardAboutChoices.Single(x => x.Chosen).Word);
        }

        private static ContactPageService NewService(ApplicationDbContext context)
        {
            return new ContactPageService(new ServicesService(new EfDeletableEntityRepository<Service>(context)));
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
