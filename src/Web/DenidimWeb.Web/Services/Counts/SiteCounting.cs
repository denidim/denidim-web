namespace DenidimWeb.Web.Services.Counts
{
    using System;
    using System.Linq;

    using DenidimWeb.Data.Models;

    using Microsoft.AspNetCore.Http;

    // The rules of the site's count of what its visitors do: which of the page script's words is
    // which count, whose browser is counted, and the mark that leaves a browser out.
    //
    // UK law lets a website count its visits without asking first, for statistics that improve
    // the site, as long as it says so and gives a simple way to object. /privacy and /cookies
    // say so, and the switch on /cookies is the way to object. A browser that objected is not
    // sent the counting script at all (the CountScript view component), and anything that still
    // reaches the count from it is left out here.
    public static class SiteCounting
    {
        // The words the page script sends (wwwroot/js/count.js). The two forms name themselves
        // with theirs in a data-count-form attribute.
        public const string VisitWord = "visit";

        public const string ConceptWord = "concept";

        public const string ContactWord = "contact";

        public const string CallWord = "call";

        public const string EmailWord = "email";

        // The values of the mark. A visitor's browser only ever gets "no", by pressing "Don't
        // count my visits". "yes" is for our own browsers: the dashboard's button puts one back
        // into the count, and the mark stops the panel from taking it out again.
        public const string Counted = "yes";

        public const string NotCounted = "no";

        // About 13 months, as /cookies says: the longest a browser keeps a cookie is 400 days.
        private static readonly TimeSpan MarkLifetime = TimeSpan.FromDays(400);

        // What a program that reads pages calls itself. Search engines, link previews, speed
        // tests and browsers driven by a script all name themselves in one of these ways.
        private static readonly string[] RobotMarks =
        {
            "bot", "crawl", "spider", "slurp", "headless", "lighthouse", "pagespeed", "facebookexternalhit", "preview",
        };

        // A visit is kept as one of two counts, by the kind of device it came from. Anything
        // else is not a count.
        public static SiteCountKind? KindOf(string word, string userAgent)
        {
            return word switch
            {
                VisitWord => IsPhone(userAgent) ? SiteCountKind.VisitOnPhone : SiteCountKind.VisitOnComputer,
                ConceptWord => SiteCountKind.ConceptOpened,
                ContactWord => SiteCountKind.ContactOpened,
                CallWord => SiteCountKind.CallTapped,
                EmailWord => SiteCountKind.EmailTapped,
                _ => null,
            };
        }

        // A browser that does not say what it is counts as a robot too: every real one does.
        public static bool IsRobot(string userAgent)
        {
            return string.IsNullOrWhiteSpace(userAgent)
                || RobotMarks.Any(mark => userAgent.Contains(mark, StringComparison.OrdinalIgnoreCase));
        }

        // Phones and Android tablets say "Mobi" or "Android". An iPad says it is a Mac, and is
        // counted as a computer.
        public static bool IsPhone(string userAgent)
        {
            return userAgent != null
                && (userAgent.Contains("Mobi", StringComparison.OrdinalIgnoreCase)
                    || userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase)
                    || userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase));
        }

        // Whether the browser's pages carry the counting script: not signed in to the admin
        // panel, and not marked as left out.
        public static bool IsCounted(HttpContext httpContext)
        {
            return httpContext.User?.Identity?.IsAuthenticated != true
                && !IsMarkedNotCounted(httpContext.Request);
        }

        // Whose doings are added to the count: a counted browser that is a person's and not a
        // robot's, on a page of this site. A browser says "same-origin" when the request comes
        // from a page of this site; one too old to say anything is believed.
        public static bool IsAVisitor(HttpContext httpContext)
        {
            HttpRequest request = httpContext.Request;
            string from = request.Headers["Sec-Fetch-Site"].ToString();

            return IsCounted(httpContext)
                && !IsRobot(request.Headers.UserAgent.ToString())
                && (from.Length == 0 || from == "same-origin");
        }

        public static bool IsMarkedNotCounted(HttpRequest request)
        {
            return request.Cookies[SiteCookies.CountMark] == NotCounted;
        }

        public static bool IsMarkedCounted(HttpRequest request)
        {
            return request.Cookies[SiteCookies.CountMark] == Counted;
        }

        public static bool HasMark(HttpRequest request)
        {
            return request.Cookies.ContainsKey(SiteCookies.CountMark);
        }

        // Essential, so it is written before the cookie notice is answered: it keeps a choice the
        // browser's own user made, or our own setting in our own browser.
        public static void Mark(HttpContext httpContext, bool counted)
        {
            httpContext.Response.Cookies.Append(
                SiteCookies.CountMark,
                counted ? Counted : NotCounted,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.Add(MarkLifetime),
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = httpContext.Request.IsHttps,
                });
        }

        // "Count my visits again" on /cookies takes the mark away: the browser is back as it was
        // before the first press, with no cookie of ours kept for the count.
        public static void Unmark(HttpContext httpContext)
        {
            httpContext.Response.Cookies.Delete(
                SiteCookies.CountMark,
                new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = httpContext.Request.IsHttps,
                });
        }
    }
}
