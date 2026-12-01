namespace DenidimWeb.Web.Controllers
{
    using DenidimWeb.Common;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class HomeController : BaseController
    {
        public IActionResult Index()
        {
            this.SetPageMeta(
                GlobalConstants.SystemName,
                description: null,
                canonical: this.Url.Action(nameof(this.Index), "Home", null, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View();
        }
    }
}
