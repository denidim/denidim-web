namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    // The panel's start page, at AdminAddresses.Start, where signing in lands.
    public class DashboardController : AdministrationController
    {
        [HttpGet]
        public IActionResult Index()
        {
            this.SetPageMeta("Dashboard", description: null, canonical: null);
            return this.View();
        }
    }
}
