namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using DenidimWeb.Common;
    using DenidimWeb.Web.Controllers;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    // The base of every controller of the admin panel but its door. BaseController already
    // closes a controller to a browser that is not signed in; this asks for the administrator's
    // role on top. A controller of the area that inherits anything else is open to whoever is
    // signed in, so a test walks every address of the area (AdministrationGateWebTests).
    [Area(AreaName)]
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public abstract class AdministrationController : BaseController
    {
        public const string AreaName = "Administration";
    }
}
