namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The questions people ask before they start, each with its answer and, when it is about a
    // single service, tied to that service. Runs after ServicesSeeder.
    //
    // A question is known by its code (FaqCodes), which the admin panel cannot change. Each
    // question of the list whose code no row has is added, and a row that is there is not
    // touched: a question whose wording changed keeps its code and is not added again, and a
    // deleted one keeps its row and is not brought back.
    internal class FaqsSeeder : ISeeder
    {
        public void Seed(ApplicationDbContext dbContext)
        {
            List<string> taken = Taken(dbContext).ToList();
            Dictionary<string, Service> services = Services(dbContext).ToDictionary(x => x.Slug);

            dbContext.Faqs.AddRange(Missing(taken, services));
        }

        public async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            List<string> taken = await Taken(dbContext).ToListAsync(cancellationToken);
            Dictionary<string, Service> services = await Services(dbContext).ToDictionaryAsync(x => x.Slug, cancellationToken);

            dbContext.Faqs.AddRange(Missing(taken, services));
        }

        // The questions of the list whose code is not taken.
        internal static IEnumerable<Faq> Missing(ICollection<string> taken, IReadOnlyDictionary<string, Service> services)
        {
            return All(services).Where(x => !taken.Contains(x.Code));
        }

        internal static IReadOnlyList<Faq> All(IReadOnlyDictionary<string, Service> services)
        {
            Service website = services[ServiceSlugs.Website];
            Service booking = services[ServiceSlugs.WebsiteWithBooking];
            Service shop = services[ServiceSlugs.OnlineShop];
            Service system = services[ServiceSlugs.CustomSystem];
            Service businessOnline = services[ServiceSlugs.BusinessOnline];
            Service support = services[ServiceSlugs.Support];
            Service localSeo = services[ServiceSlugs.LocalSeo];
            Service socialMedia = services[ServiceSlugs.SocialMedia];

            return new[]
            {
                Question(
                    FaqCodes.FreeConcept,
                    "Is the free homepage concept really free, with no catch?",
                    "Yes. You answer three short questions, we design your homepage and email it to you within 24 hours. If you like it, we agree the full site in writing. If it is not for you, that is the end of it. No pushy calls and no invoice.",
                    order: 10),
                Question(
                    FaqCodes.OwnSite,
                    "Do I really own the website, or am I renting it?",
                    "You own it outright once it is paid for: the code, the texts we wrote for it and your domain name, which is bought in your own name. You are never locked into a monthly contract just to keep your own website online.",
                    order: 20),
                Question(
                    FaqCodes.PaymentPlans,
                    "How do I pay for a website?",
                    "A small-business website (from {website}) is paid 50/50, half to start and half before launch, or in three equal payments of {website-in-three}. Booking sites (from {booking}), shops (from {shop}) and custom systems (from {system}) are paid in stages set out in your written offer.",
                    order: 30),
                Question(
                    FaqCodes.DomainAndEmail,
                    "Do I need to buy a domain and email before we talk?",
                    "No. If you already have a domain we work with it. If you do not, we help you buy it in your own name (usually around £10 a year) and set up email on your domain as part of the build.",
                    order: 40),
                Question(
                    FaqCodes.MoveUp,
                    "What if I start with a small site and want booking or a shop later?",
                    "You do not start from scratch. If you move up to a bigger service within 12 months, you pay only the difference between the two prices. For example, it costs {move-up-booking} to move from a website to a website with online booking.",
                    order: 50),
                Question(
                    FaqCodes.AfterTwoMonths,
                    "What happens after the two included months of support?",
                    "After two months you can stay on monthly support (from {support} a month for hosting, backups, updates and small changes) or move the site to your own hosting. Either way, the site is yours.",
                    order: 60),
                Question(
                    FaqCodes.WhoWritesText,
                    "Do I have to write all the text myself?",
                    "No. We send you a short questionnaire or talk it through on the phone, and we write the page texts from your answers. You provide photos of your real work, or we tell you which ones to take on your phone.",
                    order: 70),
                Question(
                    FaqCodes.OutsideSurrey,
                    "Do you only work with businesses in Surrey?",
                    "No. We are based in Surrey, so local firms can meet in person if they prefer, and we build sites for businesses across London and the rest of the UK by phone and email.",
                    order: 80),
                Question(
                    FaqCodes.WebsiteTimeline,
                    "How long does a small-business website take?",
                    "Two to three weeks from the day we have your answers and photos, including two rounds of changes before launch.",
                    order: 90,
                    service: website),
                Question(
                    FaqCodes.WebsiteExtraPages,
                    "What if I need more than six pages?",
                    "Extra pages can be added at a fixed price per page, listed on our pricing page, or you can move up to a larger package when your firm grows.",
                    order: 100,
                    service: website),
                Question(
                    FaqCodes.BookingDouble,
                    "Can two customers accidentally book the same hour?",
                    "No. Once a slot is booked it is removed from the calendar immediately, and you control your working hours and days off in your own admin panel.",
                    order: 110,
                    service: booking),
                Question(
                    FaqCodes.BookingPayments,
                    "Can customers pay a deposit when they book?",
                    "Yes. Card deposits, automatic invoices and yearly email reminders are available as fixed-price add-ons on top of the booking site.",
                    order: 120,
                    service: booking),
                Question(
                    FaqCodes.ShopProducts,
                    "Who adds the products to my online shop?",
                    "We enter your first 20 products and give you an hour of training so you can add, edit and manage stock yourself from the admin panel whenever you like.",
                    order: 130,
                    service: shop),
                Question(
                    FaqCodes.ShopFees,
                    "Do you take a cut of my sales?",
                    "No. Card payments go straight to your own Stripe account. You pay only Stripe's standard card fee and nothing extra to us.",
                    order: 140,
                    service: shop),
                Question(
                    FaqCodes.SystemSpec,
                    "Why does a custom system start with a paid written description?",
                    "Because guessing the price of custom software ends badly for both sides. For {description} we map out every screen, rule, price and timescale in writing first. If you go ahead, that {description} comes off the final price.",
                    order: 150,
                    service: system),
                Question(
                    FaqCodes.BusinessOnlineCredit,
                    "If I buy Business online now, do I pay again when I want a website?",
                    "No. If you order a website from us within 12 months, the full {price} comes off the price of your website.",
                    order: 160,
                    service: businessOnline),
                Question(
                    FaqCodes.SupportSmallChange,
                    "What counts as a small change under monthly support?",
                    "Anything that takes about ten minutes: updating a price, swapping photos, changing opening hours or fixing a paragraph. Larger jobs are priced in advance or charged at {hour} an hour.",
                    order: 170,
                    service: support),
                Question(
                    FaqCodes.SeoSixMonths,
                    "Why does local SEO have a six-month minimum?",
                    "Most of the heavy work happens in month one: the audit, fixing every title and description, tidying your Google profile and publishing up to 10 new pages. The six-month term spreads that work without charging a big upfront set-up fee, and Google takes a few months to move pages up.",
                    order: 180,
                    service: localSeo),
                Question(
                    FaqCodes.SocialGroups,
                    "Who posts in local Facebook groups?",
                    "You do, from your own profile, because most local groups block business pages and agencies. Every month we send you a ready-made calendar with the exact groups, days and text so you just copy and post in two minutes a day.",
                    order: 190,
                    service: socialMedia),
            };
        }

        private static Faq Question(
            string code,
            string question,
            string answer,
            int order,
            Service service = null)
        {
            return new Faq
            {
                Code = code,
                Question = question,
                Answer = answer,
                DisplayOrder = order,
                IsVisible = true,
                Service = service,
            };
        }

        // The codes that are taken, a deleted question's included.
        private static IQueryable<string> Taken(ApplicationDbContext dbContext)
        {
            return dbContext.Faqs.IgnoreQueryFilters().Where(x => x.Code != null).Select(x => x.Code);
        }

        // A deleted service is read too, so that the list can still name it.
        private static IQueryable<Service> Services(ApplicationDbContext dbContext)
        {
            return dbContext.Services.IgnoreQueryFilters();
        }
    }
}
