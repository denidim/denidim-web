namespace DenidimWeb.Web.Controllers
{
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Seo;
    using DenidimWeb.Web.Services;
    using DenidimWeb.Web.ViewModels.Seo;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http.Extensions;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class SeoController : BaseController
    {
        private readonly ISitemapService sitemap;

        public SeoController(ISitemapService sitemap)
        {
            this.sitemap = sitemap;
        }

        // The list of pages a search engine is asked to read: the pages the site shows today
        // (SitemapAddresses), each made whole with the request's own scheme and host.
        [Route("sitemap.xml")]
        public async Task<IActionResult> Sitemap()
        {
            SitemapViewModel pages = await this.sitemap.GetAsync();

            var urls = SitemapAddresses.Of(pages)
                .Select(path => UriHelper.BuildAbsolute(this.Request.Scheme, this.Request.Host, this.Request.PathBase, path));

            var content = SitemapXmlBuilder.Build(urls);

            return this.Content(content, "application/xml", Encoding.UTF8);
        }
    }
}
