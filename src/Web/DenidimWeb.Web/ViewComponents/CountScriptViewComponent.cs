namespace DenidimWeb.Web.ViewComponents
{
    using DenidimWeb.Web.Services.Counts;

    using Microsoft.AspNetCore.Mvc;

    // The tag of the counting script (wwwroot/js/count.js), on the public pages of a browser that
    // is counted. A view component and not a partial view, because whether the tag is written is
    // a rule (SiteCounting.IsCounted), and a view decides nothing itself. A browser that pressed
    // "Don't count my visits", or is signed in to the admin panel, is not sent the script at all:
    // when someone objects, the law asks that their device is no longer accessed for the count.
    public class CountScriptViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            if (!SiteCounting.IsCounted(this.HttpContext))
            {
                return this.Content(string.Empty);
            }

            return this.View();
        }
    }
}
