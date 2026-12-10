namespace DenidimWeb.Web.Services.Forms
{
    using System;
    using System.Globalization;
    using System.Net;
    using System.Net.Sockets;
    using System.Threading;
    using System.Threading.RateLimiting;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.RateLimiting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    // How often one visitor may send the public forms. ASP.NET Core's own rate limiter does the
    // counting; this says who counts as one visitor and how many is too many.
    public static class RateLimits
    {
        // One allowance for the public forms together.
        public const string FormsPolicy = "forms";

        // The door of the admin panel: the sign-in form and signing out. The same numbers as the
        // public forms, counted apart, so a run of tries at the door does not stop the public
        // forms, and the forms do not use up the door's tries.
        public const string AccountPolicy = "account";

        // The pages' script saying what a visitor did, and the switch on /cookies that leaves a
        // browser out of the count. A page sends three words at the most. An allowance of its
        // own, so the count cannot use up the forms' tries, and the other way round.
        public const string CountsPolicy = "counts";

        public const string FormPostsKey = "RateLimiting:FormPostsPerWindow";

        public const string FormWindowMinutesKey = "RateLimiting:FormWindowMinutes";

        public const string CountsKey = "RateLimiting:CountsPerMinute";

        // Ten, not fewer: a submission the form's own rules refuse counts too, and a mobile
        // network can put many visitors behind one address.
        private const int DefaultFormPosts = 10;

        private const int DefaultFormWindowMinutes = 10;

        private const int DefaultCountsPerMinute = 60;

        public static void Configure(RateLimiterOptions options)
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(FormsPolicy, httpContext => SentFormsWindow(httpContext, FormsPolicy));
            options.AddPolicy(AccountPolicy, httpContext => SentFormsWindow(httpContext, AccountPolicy));
            options.AddPolicy(CountsPolicy, CountsWindow);
            options.OnRejected = OnRejectedAsync;
        }

        // Who counts as one visitor: the address the request came from. An IPv6 address is cut to
        // its first half, the part a provider gives to one customer; the second half is the
        // customer's to change at will, which would otherwise be a fresh allowance each time.
        public static string ClientKey(IPAddress address)
        {
            if (address == null)
            {
                return "unknown";
            }

            if (address.IsIPv4MappedToIPv6)
            {
                address = address.MapToIPv4();
            }

            if (address.AddressFamily != AddressFamily.InterNetworkV6)
            {
                return address.ToString();
            }

            var bytes = address.GetAddressBytes();
            Array.Clear(bytes, 8, 8);
            return new IPAddress(bytes) + "/64";
        }

        // A policy's own counter for each visitor. Only a form that is sent is counted: a policy
        // is set on the actions that take a form, never on a page that shows one. The limits are
        // read when a visitor's counter is first made, not when the app starts, so a test host
        // can set its own.
        private static RateLimitPartition<string> SentFormsWindow(HttpContext httpContext, string policy)
        {
            IConfiguration configuration = httpContext.RequestServices.GetRequiredService<IConfiguration>();
            var permits = Read(configuration, FormPostsKey, DefaultFormPosts);
            var minutes = Read(configuration, FormWindowMinutesKey, DefaultFormWindowMinutes);

            return RateLimitPartition.GetFixedWindowLimiter(
                policy + ":" + ClientKey(httpContext.Connection.RemoteIpAddress),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permits,
                    Window = TimeSpan.FromMinutes(minutes),
                    QueueLimit = 0,
                });
        }

        // A minute's allowance for each visitor, read the same way as the forms' own.
        private static RateLimitPartition<string> CountsWindow(HttpContext httpContext)
        {
            IConfiguration configuration = httpContext.RequestServices.GetRequiredService<IConfiguration>();
            var permits = Read(configuration, CountsKey, DefaultCountsPerMinute);

            return RateLimitPartition.GetFixedWindowLimiter(
                CountsPolicy + ":" + ClientKey(httpContext.Connection.RemoteIpAddress),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permits,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
        }

        // The answer is a bare 429. A browser sending a form is then shown the site's own "too
        // many attempts" page (the status pages in Program.cs).
        private static ValueTask OnRejectedAsync(OnRejectedContext context, CancellationToken cancellationToken)
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter))
            {
                context.HttpContext.Response.Headers.RetryAfter =
                    ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
            }

            // The path, not the address: the log says what was hit without holding who by.
            context.HttpContext.RequestServices
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(typeof(RateLimits))
                .LogWarning("Rate limit reached on {Method} {Path}", context.HttpContext.Request.Method, context.HttpContext.Request.Path);

            return ValueTask.CompletedTask;
        }

        private static int Read(IConfiguration configuration, string key, int fallback)
        {
            return int.TryParse(configuration[key], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value > 0
                ? value
                : fallback;
        }
    }
}
