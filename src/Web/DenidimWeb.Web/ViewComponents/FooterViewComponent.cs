namespace DenidimWeb.Web.ViewComponents
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;

    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    // The foot of every page. A view component and not a partial view, because its lists of
    // services and of kinds of business come from the database and a view asks for nothing
    // itself.
    public class FooterViewComponent : ViewComponent
    {
        private readonly IServicesService services;
        private readonly ISectorsService sectors;
        private readonly ILogger<FooterViewComponent> logger;

        public FooterViewComponent(IServicesService services, ISectorsService sectors, ILogger<FooterViewComponent> logger)
        {
            this.services = services;
            this.sectors = sectors;
            this.logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new FooterViewModel
            {
                Services = await this.OrNoneAsync(this.services.GetLinksAsync, "services"),
                Sectors = await this.OrNoneAsync(this.sectors.GetLinksAsync, "kinds of business"),
            };

            return this.View(model);
        }

        // Every page wears this footer, the page that says "something broke" among them. If the
        // database is what broke, a failure here would take that page down too and leave the
        // visitor with the browser's blank error screen. So whatever goes wrong, the footer is
        // shown without the list, and the failure is logged.
        private async Task<IReadOnlyList<PageLinkViewModel>> OrNoneAsync(Func<Task<IReadOnlyList<PageLinkViewModel>>> read, string what)
        {
            try
            {
                return await read();
            }
            catch (Exception exception)
            {
                this.logger.LogError(exception, "The footer could not read the {What} and is shown without them.", what);
                return Array.Empty<PageLinkViewModel>();
            }
        }
    }
}
