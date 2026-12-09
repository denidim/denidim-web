namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    public sealed class FaqsSeederTests : IDisposable
    {
        // The pound sign by its number, for the reason ServicesSeederTests gives.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task AFreshDatabaseGetsAllNineteenQuestionsInOrder()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<Faq> faqs = await context.Faqs
                .Include(x => x.Service)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();

            Assert.Equal(19, faqs.Count);
            Assert.All(faqs, x => Assert.True(x.IsVisible));
            Assert.Equal(8, faqs.Count(x => x.ServiceId == null));
            Assert.Equal(11, faqs.Count(x => x.ServiceId != null));
            Assert.Equal(8, faqs.Where(x => x.Service != null).Select(x => x.Service.Slug).Distinct().Count());
        }

        [Fact]
        public async Task EverySeededQuestionFitsItsColumns()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (Faq faq in await context.Faqs.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(faq, new ValidationContext(faq), problems, validateAllProperties: true);

                Assert.True(fits, faq.Code + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        [Fact]
        public void EveryQuestionOfTheListHasACodeOfItsOwn()
        {
            Dictionary<string, Service> services = ServicesSeeder.All().ToDictionary(x => x.Slug);
            List<string> codes = FaqsSeeder.All(services).Select(x => x.Code).ToList();

            Assert.All(codes, x => Assert.False(string.IsNullOrEmpty(x)));
            Assert.Equal(codes.Count, codes.Distinct(StringComparer.Ordinal).Count());
        }

        // Every price mark in a seeded answer must resolve when the page renders it, and none of
        // our own prices may be hardcoded as a pound number.
        [Fact]
        public async Task EverySeededAnswerResolvesEveryPriceMarkAndHardcodesNoneOfOurPrices()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            ServicePricesViewModel prices = await new ServicesService(new EfDeletableEntityRepository<Service>(context)).GetPricesAsync();
            Dictionary<string, string> siteMarks = PriceMarks.From(prices);

            foreach (Faq faq in await context.Faqs.Include(x => x.Service).ToListAsync())
            {
                var marks = new Dictionary<string, string>(siteMarks);
                if (faq.Service != null)
                {
                    marks[PriceMarks.Price] = PriceText.Of(faq.Service.Price, faq.Service.IsPriceFrom);
                }

                string filled = PriceMarks.Fill(faq.Answer, marks);
                Assert.Empty(PriceMarks.In(filled));

                // Only the third-party domain ballpark ("around £10 a year") carries a pound sign.
                string withoutDomainPrice = faq.Code == FaqCodes.DomainAndEmail
                    ? Regex.Replace(faq.Answer, "around " + Pound + "10 a year", string.Empty)
                    : faq.Answer;
                Assert.DoesNotContain(Pound, withoutDomainPrice);
            }
        }

        [Fact]
        public async Task AQuestionChangedLaterIsNotDuplicatedOrOverwrittenByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Faq first = await context.Faqs.SingleAsync(x => x.Code == FaqCodes.FreeConcept);
                first.Question = "Is the homepage concept free?";
                first.Answer = "Updated answer.";
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            Faq kept = await after.Faqs.SingleAsync(x => x.Code == FaqCodes.FreeConcept);

            Assert.Equal(19, await after.Faqs.CountAsync());
            Assert.Equal("Is the homepage concept free?", kept.Question);
            Assert.Equal("Updated answer.", kept.Answer);
        }

        [Fact]
        public async Task ADeletedQuestionIsNotBroughtBackByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Faq faq = await context.Faqs.SingleAsync(x => x.Code == FaqCodes.SocialGroups);
                faq.IsDeleted = true;
                faq.DeletedOn = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(18, await after.Faqs.CountAsync());
            Assert.Equal(19, await after.Faqs.IgnoreQueryFilters().CountAsync());
        }

        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new FaqsSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
