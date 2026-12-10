namespace DenidimWeb.Web
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Business;
    using DenidimWeb.Services.Data.Dashboard;
    using DenidimWeb.Services.Data.Emails;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Services.Data.Faq;
    using DenidimWeb.Services.Data.Home;
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Pricing;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Seo;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Services.Data.SiteCounts;
    using DenidimWeb.Services.Messaging;
    using DenidimWeb.Web.Services.Accounts;
    using DenidimWeb.Web.Services.Forms;

    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.DataProtection.KeyManagement;
    using Microsoft.AspNetCore.DataProtection.Repositories;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    using WebOptimizer;

    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            ConfigureServices(builder.Services, builder.Configuration);
            WebApplication app = builder.Build();
            await PrepareDatabaseAsync(app);
            Configure(app);
            await app.RunAsync();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // The connection string is never in a tracked file: user secrets on a developer's
            // machine, the environment on the server (README.md says how to set it). It is read
            // when the database is first asked for, so the tests, which swap the database for one
            // in memory, never come here.
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "The database is not configured. Set ConnectionStrings:DefaultConnection; README.md says how.");
                }

                options.UseNpgsql(connectionString);
                options.UseApplicationSeeding();
            });

            // Accounts for the admin panel. AddIdentity, not AddDefaultIdentity: it brings the
            // sign-in services without the ready-made pages, so nobody can open a "Register"
            // page that nobody wrote. It brings no maker of one-time codes either, and the link
            // for a forgotten password carries one: AddDefaultTokenProviders adds them.
            services.AddIdentity<ApplicationUser, ApplicationRole>(IdentityOptionsProvider.GetIdentityOptions)
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            // A link for a new password works for two hours, not Identity's one day: a link left
            // in an inbox opens the whole panel, and two hours is long enough to use it.
            services.Configure<DataProtectionTokenProviderOptions>(
                options => options.TokenLifespan = TimeSpan.FromHours(AccountRules.ResetLinkHours));

            // Where a browser is sent from an address of the admin panel when it is not signed
            // in as the administrator. Set after AddIdentity, which sets its own: /Account/Login,
            // a page this site does not have. The cookie keeps the framework's name, which
            // /cookies names (SiteCookies).
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = AdminAddresses.SignIn;
                options.AccessDeniedPath = AdminAddresses.SignIn;
            });

            // The keys that sign the login cookie, the antiforgery tokens and the time stamp on
            // each public form. Told nothing, the framework keeps them in the user's profile,
            // which on the server is inside the container, and a deploy throws the container
            // away: every deploy would sign the admin out and make a form that was open at that
            // moment come back "that didn't go through". With DataProtection:KeysPath set (a
            // folder on a Docker volume) the keys outlive the container. Not set, as on a
            // developer's machine, nothing changes. The setting is read when the keys are first
            // asked for, not on this line, so it counts whichever source it comes from.
            services.AddOptions<KeyManagementOptions>().Configure<IConfiguration, ILoggerFactory>(
                (options, settings, loggerFactory) =>
                {
                    string keysPath = settings["DataProtection:KeysPath"];
                    if (!string.IsNullOrWhiteSpace(keysPath))
                    {
                        options.XmlRepository = new FileSystemXmlRepository(new DirectoryInfo(keysPath), loggerFactory);
                    }
                });

            services.Configure<CookiePolicyOptions>(
                options =>
                {
                    options.CheckConsentNeeded = context => true;

                    // Lax, not None: these are ordinary first-party cookies with no cross-site
                    // need.
                    options.MinimumSameSitePolicy = SameSiteMode.Lax;
                });

            // A form's confirmation ("we've received your enquiry") reaches the next page through
            // the TempData cookie. With CheckConsentNeeded on, a non-essential cookie is never
            // written until the visitor accepts the notice, so the confirmation would silently
            // vanish. It carries no tracking data and exists only to answer a request the visitor
            // just made: strictly necessary, like the antiforgery cookie.
            services.Configure<CookieTempDataProviderOptions>(options => options.Cookie.IsEssential = true);

            // The live site runs behind Caddy, which ends the HTTPS connection and passes the
            // request on over plain HTTP inside the server. Without this, Request.Scheme reads
            // "http" for every request whatever the browser used, which breaks Secure cookies
            // and every absolute address built from the request (the canonical link, the
            // sitemap).
            //
            // The known networks and proxies are cleared, not pinned to Caddy's address, because
            // Docker gives that address out afresh. That is safe only because the site's
            // container publishes no port of its own: Caddy is the one thing that can reach it,
            // so nothing else is in a position to send it a made-up X-Forwarded-* header.
            services.Configure<ForwardedHeadersOptions>(
                options =>
                {
                    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor
                        | ForwardedHeaders.XForwardedProto
                        | ForwardedHeaders.XForwardedHost;
                    options.KnownIPNetworks.Clear();
                    options.KnownProxies.Clear();
                });

            // A browser that has seen the site goes to it over HTTPS only, for a year, where
            // ASP.NET's own default is 30 days (UseHsts below, outside Development). This address
            // only, not its subdomains, and not on the browsers' preload list, which is slow to
            // leave.
            services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));

            services.AddControllersWithViews(
                options =>
                {
                    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
                });

            // An address built from a controller's and an action's names is written in lower
            // case, like every address written out in SiteAddresses. Without it it keeps their
            // capitals, and the same page has two spellings.
            services.AddRouting(options => options.LowercaseUrls = true);

            // WebOptimizer: the stylesheets combined into one minified file each, the public
            // pages' and the admin panel's, in the order SiteStylesheets and AdminStylesheets
            // list them. Its tag helper stamps a layout's link with a hash of the combined
            // content, so a change in any source file changes the address and no browser keeps a
            // stale copy.
            services.AddWebOptimizer(pipeline =>
            {
                AddStylesheetBundle(pipeline, SiteStylesheets.BundleRoute, SiteStylesheets.SourceFiles);
                AddStylesheetBundle(pipeline, AdminStylesheets.BundleRoute, AdminStylesheets.SourceFiles);
            });

            // Set here, not left to the package's defaults, so what each environment does is
            // written down. Live: pages link the one combined file, and browsers may keep it for
            // a year, since its address changes when its content does. Development: pages link
            // each source file by itself, which is easier to debug. No disk cache anywhere: the
            // bundle is rebuilt in memory after a start, and nothing is written next to the app.
            services.AddOptions<WebOptimizerOptions>().Configure<IHostEnvironment>((options, environment) =>
            {
                bool isLive = !environment.IsDevelopment();
                options.EnableTagHelperBundling = isLive;
                options.EnableCaching = isLive;
                options.EnableDiskCache = false;
            });

            // Data repositories
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

            // Application services
            services.AddTransient<IEmailSender>(sp =>
            {
                var apiKey = configuration["Brevo:ApiKey"];
                if (!string.IsNullOrWhiteSpace(apiKey))
                {
                    // A copy of the site that is not the live one marks its subjects, so a test
                    // email does not read like a real one.
                    IEmailSender brevo = new BrevoEmailSender(apiKey);
                    var subjectPrefix = configuration["Email:SubjectPrefix"];
                    return string.IsNullOrWhiteSpace(subjectPrefix) ? brevo : new SubjectPrefixEmailSender(brevo, subjectPrefix);
                }

                // On a developer's machine nothing is sent. Anywhere else a missing key is a
                // mistake, and it is better to fail than to thank a visitor for a message that
                // went nowhere.
                if (sp.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
                {
                    return new NullMessageSender();
                }

                throw new InvalidOperationException("Brevo is not configured for this environment. Set Brevo:ApiKey before the forms take enquiries.");
            });
            services.AddTransient<IEnquiryEmails, EnquiryEmails>();
            services.AddTransient<IAccountEmails, AccountEmails>();
            services.AddTransient<IEnquiriesService, EnquiriesService>();
            services.AddTransient<IEnquiryAdminService, EnquiryAdminService>();
            services.AddTransient<IPortfolioService, PortfolioService>();
            services.AddTransient<ISectorsService, SectorsService>();
            services.AddTransient<IPlacesService, PlacesService>();
            services.AddTransient<IPlacePageService, PlacePageService>();
            services.AddTransient<IReviewsService, ReviewsService>();
            services.AddTransient<IReviewsPageService, ReviewsPageService>();
            services.AddTransient<IReviewAdminService, ReviewAdminService>();
            services.AddTransient<ISiteCountsService, SiteCountsService>();
            services.AddTransient<IDashboardService, DashboardService>();
            services.AddTransient<IServicesService, ServicesService>();
            services.AddTransient<IPriceListService, PriceListService>();
            services.AddTransient<IServicePageService, ServicePageService>();
            services.AddTransient<IAllServicesPageService, AllServicesPageService>();
            services.AddTransient<IPricingPageService, PricingPageService>();
            services.AddTransient<IAboutPageService, AboutPageService>();
            services.AddTransient<ITermsPageService, TermsPageService>();
            services.AddTransient<IHowItWorksPageService, HowItWorksPageService>();
            services.AddTransient<IPrivacyPageService, PrivacyPageService>();
            services.AddTransient<ICookiesPageService, CookiesPageService>();
            services.AddTransient<IFaqsService, FaqsService>();
            services.AddTransient<IFaqPageService, FaqPageService>();
            services.AddTransient<IBusinessRecord, BusinessRecord>();
            services.AddTransient<ISitemapService, SitemapService>();
            services.AddTransient<IHomePageService, HomePageService>();
            services.AddTransient<IWorkPageService, WorkPageService>();
            services.AddTransient<IExamplePageService, ExamplePageService>();
            services.AddTransient<ISectorPageService, SectorPageService>();
            services.AddTransient<IContactPageService, ContactPageService>();
            services.AddTransient<IConceptPageService, ConceptPageService>();
            services.AddTransient<FirstAdministrator>();
            services.AddTransient<IAdminAccountService, AdminAccountService>();

            // Abuse protection on the public forms. The clock is a service so a test can set the
            // time a form was shown and the time it came back.
            services.TryAddSingleton(TimeProvider.System);
            services.AddTransient<IFormGuard, FormGuard>();
            services.AddRateLimiter(RateLimits.Configure);

            // Five seconds to ask Cloudflare about a Turnstile token. If no answer comes the
            // submission is let through (TurnstileVerifier says why), so this is also the longest
            // a visitor waits on it.
            services.AddHttpClient<ITurnstileVerifier, TurnstileVerifier>(client => client.Timeout = TimeSpan.FromSeconds(5));
        }

        // Bring the database up to date on start-up, then make the administrator's account if it
        // has none. Migrate() and EnsureCreated() also seed it: the seeding is attached to the
        // database where it is registered above (UseApplicationSeeding), and EF runs it when
        // either is done. The account comes after, because it needs the administrator's role,
        // which the seeding adds.
        private static async Task PrepareDatabaseAsync(WebApplication app)
        {
            using IServiceScope serviceScope = app.Services.CreateScope();
            ApplicationDbContext dbContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // The migrations are written for PostgreSQL, so they can only be replayed against
            // PostgreSQL. A host on any other provider is a test host on Sqlite in memory, which
            // builds the tables from the model instead. The live site and a developer's machine
            // both take the Migrate() branch.
            if (dbContext.Database.IsNpgsql())
            {
                dbContext.Database.Migrate();
            }
            else
            {
                dbContext.Database.EnsureCreated();
            }

            await serviceScope.ServiceProvider.GetRequiredService<FirstAdministrator>().EnsureAsync();
        }

        private static void Configure(WebApplication app)
        {
            // Must run before everything else, including exception/HSTS handling: every later
            // middleware and every action that reads Request.Scheme/Request.Host/RemoteIpAddress
            // depends on this having already corrected them from the forwarded headers.
            app.UseForwardedHeaders();

            // Four headers on every answer, pages, files and error pages alike: the browser takes
            // a file as the type it is sent as and does not guess; another site is told only this
            // site's name as where a visitor came from, never the page's address; the site is
            // shown inside a frame only on the site itself, so no other page can lay it under
            // buttons of its own; and a page of another site that opened this one in a new window
            // gets no hold on that window, so it cannot swap the page for a fake.
            app.Use((context, next) =>
            {
                IHeaderDictionary headers = context.Response.Headers;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                headers["X-Frame-Options"] = "SAMEORIGIN";
                headers["Cross-Origin-Opener-Policy"] = "same-origin";

                // The admin panel stays out of search results through this header, and robots.txt
                // does not name it: a search engine that robots.txt keeps off a page never reads
                // the page's noindex, and may still list its address.
                if (context.Request.Path.StartsWithSegments(AdminAddresses.Start))
                {
                    headers["X-Robots-Tag"] = "noindex, nofollow";
                }

                return next(context);
            });

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // ErrorsController, not HomeController: the page that says something broke must
                // not need the services that may be what broke.
                app.UseExceptionHandler("/StatusPage/500");
                app.UseHsts();
            }

            // A response that ends in an error status with nothing in it (a page that is not
            // there, a form sent too often, a form whose token expired) is shown as the site's
            // own page for that status, which keeps the status. Without this the visitor gets the
            // browser's blank error screen. Only for a request that asked for a page: a script
            // fetching data and a crawler probing for files get the bare status, and cost no
            // page render.
            app.UseWhen(
                context => AsksForAPage(context.Request),
                branch => branch.UseStatusCodePagesWithReExecute("/StatusPage/{0}"));

            app.UseHttpsRedirection();
            app.UseWebOptimizer();
            app.UseStaticFiles(new StaticFileOptions
            {
                // A picture can be replaced in place under the same file name. With no
                // Cache-Control, browsers guess how long to keep it and go on showing the old
                // one; "no-cache" makes them re-check every time (a cheap 304 when unchanged).
                // A file asked for with "?v=" (asp-append-version) is the other way round: that
                // value is a hash of the file, so a changed file has a new address, and a browser
                // may keep this one for a year. A font is kept as long: its file name carries
                // the font's version, so a newer font is a new file and never replaces this one.
                OnPrepareResponse = context =>
                {
                    if (context.Context.Request.Query.ContainsKey("v")
                        || context.Context.Request.Path.StartsWithSegments("/fonts"))
                    {
                        context.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
                    }
                    else if (context.Context.Request.Path.StartsWithSegments("/images"))
                    {
                        context.Context.Response.Headers.CacheControl = "no-cache";
                    }
                },
            });
            app.UseCookiePolicy();

            app.UseRouting();

            // After routing, because the limits are set per action ([EnableRateLimiting]) and the
            // limiter has to know which action a request is for.
            app.UseRateLimiter();

            app.UseAuthentication();
            app.UseAuthorization();

            // The admin panel is one area, at AdminAddresses.Start. Its route comes first: the
            // default one would take "administration" for the name of a controller.
            app.MapControllerRoute("areas", "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
            app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
        }

        // The steps of the package's own AddCssBundle, written out so that one can be left out:
        // stamping the addresses inside the stylesheets with a version. The only files they name
        // are the fonts, and the public layout asks for the headline font early under the
        // address fonts.css gives it. Stamped here, the two addresses differ and the browser
        // fetches the font twice.
        private static void AddStylesheetBundle(IAssetPipeline pipeline, string route, string[] sourceFiles)
        {
            pipeline.AddBundle(route, "text/css; charset=UTF-8", sourceFiles)
                .EnforceFileExtensions(".css")
                .AdjustRelativePaths()
                .Concatenate()
                .AddResponseHeader("X-Content-Type-Options", "nosniff")
                .MinifyCss();
        }

        // A browser navigating to a page says it will take HTML; nothing else does.
        private static bool AsksForAPage(HttpRequest request)
        {
            foreach (var accept in request.Headers.Accept)
            {
                if (accept != null && accept.Contains("text/html", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
