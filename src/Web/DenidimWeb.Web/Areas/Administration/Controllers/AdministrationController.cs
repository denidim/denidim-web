namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using DenidimWeb.Common;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.Services.Counts;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;

    // The base of every controller of the admin panel but its door. BaseController already
    // closes a controller to a browser that is not signed in; this asks for the administrator's
    // role on top. A controller of the area that inherits anything else is open to whoever is
    // signed in, so a test walks every address of the area (AdministrationGateWebTests).
    [Area(AreaName)]
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public abstract class AdministrationController : BaseController
    {
        public const string AreaName = "Administration";

        // A browser that opens the panel is one of our own, and its looks at the public site are
        // not a visitor's. It is marked the first time, and from then on the count leaves it
        // out, signed in or not. The dashboard has a button that changes the mark, so it is set
        // here only where there is none.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!SiteCounting.HasMark(this.Request))
            {
                SiteCounting.Mark(this.HttpContext, counted: false);
            }

            base.OnActionExecuting(context);
        }
    }
}
