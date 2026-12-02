namespace DenidimWeb.Web.ViewComponents
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;

    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    // The foot of every page. A view component and not a partial view, because its list of
    // services comes from the database and a view asks for nothing itself.
    public class FooterViewComponent : ViewComponent
    {
        private readonly IServicesService services;
        private readonly ILogger<FooterViewComponent> logger;

        public FooterViewComponent(IServicesService services, ILogger<FooterViewComponent> logger)
        {
            this.services = services;
            this.logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new FooterViewModel
            {
                Services = await this.ServicesOrNoneAsync(),
            };

            return this.View(model);
        }

        // Every page wears this footer, the page that says "something broke" among them. If the
        // database is what broke, a failure here would take that page down too and leave the
        // visitor with the browser's blank error screen. So whatever goes wrong, the footer is
        // shown without the list, and the failure is logged.
        private async Task<IReadOnlyList<PageLinkViewModel>> ServicesOrNoneAsync()
        {
            try
            {
                return await this.services.GetLinksAsync();
            }
            catch (Exception exception)
            {
                this.logger.LogError(exception, "The footer could not read the services and is shown without them.");
                return Array.Empty<PageLinkViewModel>();
            }
        }
    }
}
