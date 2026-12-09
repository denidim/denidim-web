namespace DenidimWeb.Web.Controllers
{
    using System.Collections.Generic;
    using System.Text;

    using DenidimWeb.Web.Services;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class SeoController : BaseController
    {
        // The list of pages a search engine is asked to read. A new public page is added here;
        // a page that should not be found (an error page, the admin panel) is left out.
        [Route("sitemap.xml")]
        public IActionResult Sitemap()
        {
            var protocol = this.Request.Scheme;

            var urls = new List<string>
            {
                this.Url.Action("Index", "Home", null, protocol),
                this.Url.Action("Index", "Services", null, protocol),
                this.Url.Action("Index", "Pricing", null, protocol),
                this.Url.Action("Index", "Work", null, protocol),
                this.Url.Action("Index", "About", null, protocol),
                this.Url.Action("Index", "HowItWorks", null, protocol),
                this.Url.Action("Index", "Faq", null, protocol),
                this.Url.Action("Index", "Terms", null, protocol),
                this.Url.Action("Index", "Privacy", null, protocol),
                this.Url.Action("Index", "Cookies", null, protocol),
                this.Url.Action("Concept", "Enquiries", null, protocol),
                this.Url.Action("Contact", "Enquiries", null, protocol),
            };

            var content = SitemapXmlBuilder.Build(urls);

            return this.Content(content, "application/xml", Encoding.UTF8);
        }
    }
}
