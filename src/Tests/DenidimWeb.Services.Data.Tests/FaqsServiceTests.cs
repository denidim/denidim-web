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
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Faq;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    public sealed class FaqsServiceTests : IDisposable
    {
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task GetGroupsReturnsGeneralFirstThenEachServiceWithResolvedPrices()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            IReadOnlyList<FaqGroupViewModel> groups = await NewService(context).GetGroupsAsync();

            Assert.Equal(9, groups.Count);
            Assert.Equal("General", groups[0].Heading);
            Assert.Null(groups[0].ServiceSlug);
            Assert.Equal(8, groups[0].Items.Count);

            Assert.Equal(
                new[]
                {
                    ServiceSlugs.Website,
                    ServiceSlugs.WebsiteWithBooking,
                    ServiceSlugs.OnlineShop,
                    ServiceSlugs.CustomSystem,
                    ServiceSlugs.BusinessOnline,
                    ServiceSlugs.Support,
                    ServiceSlugs.LocalSeo,
                    ServiceSlugs.SocialMedia,
                },
                groups.Skip(1).Select(x => x.ServiceSlug));

            Assert.Equal(19, groups.Sum(x => x.Items.Count));
            Assert.All(groups.SelectMany(x => x.Items), item => Assert.Empty(PriceMarks.In(item.Answer)));
        }

        [Fact]
        public async Task HiddenDeletedAndHiddenServiceQuestionsAreExcluded()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Faq hidden = await context.Faqs.SingleAsync(x => x.Code == FaqCodes.OutsideSurrey);
                hidden.IsVisible = false;

                Faq deleted = await context.Faqs.SingleAsync(x => x.Code == FaqCodes.WhoWritesText);
                deleted.IsDeleted = true;
                deleted.DeletedOn = DateTime.UtcNow;

                Service seo = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.LocalSeo);
                seo.IsVisible = false;

                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            IReadOnlyList<FaqGroupViewModel> groups = await NewService(fresh).GetGroupsAsync();

            Assert.Equal(6, groups[0].Items.Count);
            Assert.DoesNotContain(groups, x => x.ServiceSlug == ServiceSlugs.LocalSeo);
        }

        [Fact]
        public async Task GetForServiceReturnsOnlyVisibleQuestionsForThatServiceWithPricesFilled()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            FaqsService service = NewService(context);

            IReadOnlyList<FaqItemViewModel> systemFaqs = await service.GetForServiceAsync(ServiceSlugs.CustomSystem);
            FaqItemViewModel spec = Assert.Single(systemFaqs);
            Assert.Contains(Pound + "500", spec.Answer);
            Assert.Empty(PriceMarks.In(spec.Answer));

            IReadOnlyList<FaqItemViewModel> businessOnlineFaqs = await service.GetForServiceAsync(ServiceSlugs.BusinessOnline);
            FaqItemViewModel credit = Assert.Single(businessOnlineFaqs);
            Assert.Contains(Pound + "350", credit.Answer);

            IReadOnlyList<FaqItemViewModel> supportFaqs = await service.GetForServiceAsync(ServiceSlugs.Support);
            FaqItemViewModel hour = Assert.Single(supportFaqs);
            Assert.Contains(Pound + "60", hour.Answer);
        }

        private static FaqsService NewService(ApplicationDbContext context)
        {
            return new FaqsService(
                new EfDeletableEntityRepository<Faq>(context),
                new ServicesService(new EfDeletableEntityRepository<Service>(context)));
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
