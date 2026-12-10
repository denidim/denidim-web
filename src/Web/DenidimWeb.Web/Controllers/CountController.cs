namespace DenidimWeb.Web.Controllers
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.SiteCounts;
    using DenidimWeb.Web.Services.Counts;
    using DenidimWeb.Web.Services.Forms;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;
    using Microsoft.Extensions.Logging;

    // Where the pages' script says that a visit was made, a form opened, or the phone number or
    // the email address tapped (wwwroot/js/count.js). One is added to that day's sum and nothing
    // else is kept: no address, no browser, nothing about the person. And the switch on
    // /cookies, which leaves a browser out of the count and puts it back.
    [AllowAnonymous]
    public class CountController : BaseController
    {
        private readonly ISiteCountsService siteCounts;
        private readonly TimeProvider timeProvider;
        private readonly ILogger<CountController> logger;

        public CountController(ISiteCountsService siteCounts, TimeProvider timeProvider, ILogger<CountController> logger)
        {
            this.siteCounts = siteCounts;
            this.timeProvider = timeProvider;
            this.logger = logger;
        }

        // The antiforgery check is off: the token it asks for is written into a form, and most
        // pages have no form. The check exists to stop another site from making a visitor's
        // browser do something as that visitor, and this does nothing as anybody. What it could
        // be misused for is padding the figures, which the limit on how often one address may
        // call it, and the rules of who is a visitor, are there for.
        //
        // The answer is the same whatever came in, and never an error: nothing here is the
        // visitor's to see or to put right.
        [HttpPost(SiteAddresses.Count)]
        [IgnoreAntiforgeryToken]
        [EnableRateLimiting(RateLimits.CountsPolicy)]
        public async Task<IActionResult> Add(string what)
        {
            SiteCountKind? kind = SiteCounting.KindOf(what, this.Request.Headers.UserAgent.ToString());
            if (kind.HasValue && SiteCounting.IsAVisitor(this.HttpContext))
            {
                try
                {
                    DateTime now = UkTime.FromUtc(this.timeProvider.GetUtcNow().UtcDateTime);
                    await this.siteCounts.AddAsync(kind.Value, DateOnly.FromDateTime(now));
                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex, "A count of what a visitor did could not be saved.");
                }
            }

            return this.NoContent();
        }

        // "Don't count my visits" on /cookies. An ordinary form, so it works without a script.
        [HttpPost(SiteAddresses.CountOff)]
        [EnableRateLimiting(RateLimits.CountsPolicy)]
        public IActionResult Off()
        {
            SiteCounting.Mark(this.HttpContext, counted: false);
            return this.Redirect(SiteAddresses.CountSwitch);
        }

        // "Count my visits again" on /cookies.
        [HttpPost(SiteAddresses.CountOn)]
        [EnableRateLimiting(RateLimits.CountsPolicy)]
        public IActionResult On()
        {
            SiteCounting.Unmark(this.HttpContext);
            return this.Redirect(SiteAddresses.CountSwitch);
        }
    }
}
