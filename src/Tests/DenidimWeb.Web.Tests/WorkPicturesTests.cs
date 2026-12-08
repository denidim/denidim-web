namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The pictures of the example sites: the row names the large file, and the small one and
    // the card's one are found beside it by a rule (WorkPictures).
    public class WorkPicturesTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public WorkPicturesTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public void TheSmallPictureIsTheLargeOneWithSmallBeforeItsEnd()
        {
            Assert.Equal("/img/work/three-ramps-garage-phone-small.webp", WorkPictures.Small("/img/work/three-ramps-garage-phone.webp"));
        }

        [Fact]
        public void TheCardPictureIsTheLargeOneWithCardBeforeItsEnd()
        {
            Assert.Equal("/img/work/three-ramps-garage-desktop-card.webp", WorkPictures.Card("/img/work/three-ramps-garage-desktop.webp"));
        }

        // A picture changed by hand to another kind of file has no small one and no card's one
        // by this rule. It is shown at its one size, not as an address that is not there.
        [Fact]
        public void APictureThatIsNotWebPIsGivenBackAsItIs()
        {
            Assert.Equal("/img/work/garage.png", WorkPictures.Small("/img/work/garage.png"));
            Assert.Equal("/img/work/garage.png", WorkPictures.Card("/img/work/garage.png"));
            Assert.Null(WorkPictures.Small(null));
        }

        // The rows and the files are written apart. A file misnamed or left out would show an
        // empty frame on the card, on every page that shows the example, and nothing would say
        // so.
        [Fact]
        public async Task EveryPictureASeededExampleNamesIsThereWithItsSmallAndCardOnes()
        {
            string webRoot = this.server.Services.GetRequiredService<IWebHostEnvironment>().WebRootPath;

            List<PortfolioProject> projects;
            using (IServiceScope scope = this.server.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                projects = await database.PortfolioProjects.IgnoreQueryFilters().ToListAsync();
            }

            IEnumerable<string> named = projects
                .SelectMany(x => new[] { x.DesktopImagePath, x.MobileImagePath })
                .SelectMany(path => new[] { path, WorkPictures.Small(path), WorkPictures.Card(path) });

            Assert.Equal(7, projects.Count);
            Assert.All(named, path => Assert.True(File.Exists(Path.Combine(webRoot, path.TrimStart('/'))), path + " is not in wwwroot."));
        }
    }
}
