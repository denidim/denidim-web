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

    using Xunit;

    public sealed class ServicesServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The links are what the footer of every page lists. A service that is hidden or
        // deleted has no page, so a link to it would lead a visitor to "not found".
        [Fact]
        public async Task TheLinksAreTheServicesThatAreShownInTheirOrder()
        {
            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Services.AddRange(
                    Service("Online shop", order: 3),
                    Service("Hidden", order: 1, visible: false),
                    Service("Website", order: 2),
                    Service("Taken down", order: 0, deleted: true),
                    Service("Local SEO", order: 7));
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            var service = new ServicesService(new EfDeletableEntityRepository<Service>(fresh));

            IReadOnlyList<PageLinkViewModel> links = await service.GetLinksAsync();

            Assert.Equal(new[] { "Website", "Online shop", "Local SEO" }, links.Select(x => x.Name));
            Assert.Equal(new[] { "website", "online-shop", "local-seo" }, links.Select(x => x.Slug));
        }

        private static Service Service(string name, int order, bool visible = true, bool deleted = false)
        {
            return new Service
            {
                Slug = name.ToLowerInvariant().Replace(' ', '-'),
                Name = name,
                MetaTitle = name,
                MetaDescription = name,
                Heading = name,
                Summary = name,
                Group = ServiceGroup.Built,
                Price = 100,
                DisplayOrder = order,
                IsVisible = visible,
                IsDeleted = deleted,
            };
        }
    }
}
