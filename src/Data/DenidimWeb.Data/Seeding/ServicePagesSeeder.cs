namespace DenidimWeb.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    // The texts of the services' own pages, and each service's place on the ladder. Runs after
    // ServicesSeeder.
    //
    // A page's texts are added once, to a service whose page has none. A service that has a
    // lede is left as it is, whatever its other blocks hold: from then on its texts are changed
    // in the admin panel, and a block emptied there on purpose must not be filled again by the
    // next start of the site.
    //
    // A text names one of our prices by its mark, such as {price}, never as a number (PriceMarks
    // in the services). A price with a pound sign in these texts is somebody else's: what the
    // firm in the example charges, or what a domain costs.
    internal class ServicePagesSeeder : ISeeder
    {
        // The heading above an example that follows a customer of the firm through its site.
        private const string CustomerUsesIt = "How your customer uses it.";

        // The heading above an example that follows the owner of the firm, for a service
        // that is done for the owner every month.
        private const string WorksForYou = "How it works for you.";

        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            // A deleted service is read too: another service may still name it as its step.
            Dictionary<string, Service> services = await dbContext.Services
                .IgnoreQueryFilters()
                .ToDictionaryAsync(x => x.Slug);

            foreach (ServicePage page in All())
            {
                if (!services.TryGetValue(page.Slug, out Service service) || !string.IsNullOrEmpty(service.Lede))
                {
                    continue;
                }

                service.Lede = page.Lede;
                service.Facts = Lines(page.Facts);
                service.ExampleHeading = page.ExampleHeading;
                service.ExampleName = page.ExampleName;
                service.ExampleSteps = Lines(page.ExampleSteps);
                service.Examples = Lines(page.Examples);
                service.Process = Lines(page.Process);
                service.Included = Lines(page.Included);
                service.NotIncluded = page.NotIncluded;
                service.LadderNote = page.LadderNote;
                service.StepBefore = Step(services, page.StepBefore);
                service.StepAfter = Step(services, page.StepAfter);
            }
        }

        internal static IReadOnlyList<ServicePage> All()
        {
            return new[]
            {
                new ServicePage
                {
                    Slug = ServiceSlugs.Website,
                    Lede = "Up to 6 pages with your logo and colours, with texts written by us, built to bring you enquiries from Google and from a phone. You pay once and the site is yours.",
                    Facts = new[]
                    {
                        "Price | {price} | Fixed, in writing, before we start.",
                        "Time | 2 to 3 weeks | After we have your answers and the photos.",
                        "Support | 2 months included | Then {support} a month.",
                        "Payment | In two halves | Or in three equal parts.",
                    },
                    ExampleHeading = CustomerUsesIt,
                    ExampleName = "an electrician in Guildford",
                    ExampleSteps = new[]
                    {
                        "Someone searches Google for \"electrician Guildford\" and opens the site on a phone.",
                        "They see the services and tap the call button, or fill in the form.",
                        "The electrician gets the enquiry by email.",
                    },
                    Included = new[]
                    {
                        "Up to 6 pages | Home, services, about the firm, prices or questions, contact, and one of your choice.",
                        "A custom design | With your logo and colours. Two rounds of changes to the design are in the price.",
                        "Works well on a phone | With buttons for calling and for WhatsApp.",
                        "An enquiry form | With spam protection. The enquiry arrives by email.",
                        "The texts, written by us | From your answers to a short questionnaire. The photos come from you.",
                        "Set-up for Google | A title and a description for each page, and a tidy Google profile.",
                        "Business online | Email on your domain and the legal pages. | " + ServiceSlugs.BusinessOnline,
                        "Two months of hosting and support | After that {support} a month, with up to 2 small changes a month.",
                    },
                    NotIncluded = "Also not in it: booking, a quote calculator and payments, which are the website with booking and quotes; a custom logo and photography; monthly SEO; and the domain, about £10 a year in your own name.",

                    // The first step of the ladder: nothing comes before it, so its note names
                    // no sum. What moving up costs is on the page of the step above.
                    LadderNote = "Move up to a website with booking and quotes within 12 months and you pay only the difference.",
                    StepAfter = ServiceSlugs.WebsiteWithBooking,
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.WebsiteWithBooking,
                    Lede = "Everything in a website, plus online booking or a quote calculator, up to 15 pages and a panel where you see every booking.",
                    Facts = new[]
                    {
                        "Price | {price} | Fixed, in writing, before we start.",
                        "Time | 3 to 4 weeks | After we have the texts and the photos.",
                        "Support | 2 months included | Then {support} a month.",
                        "Moving up | {move-up} | From a {before} website, within 12 months.",
                    },
                    ExampleHeading = CustomerUsesIt,
                    ExampleName = "an alloy wheel workshop",
                    ExampleSteps = new[]
                    {
                        "The customer picks \"Wheel repair\", enters 4 wheels of 18 inches and sees \"from £240\".",
                        "They tap \"Book a slot\" and pick Thursday at 10:00. An hour that is taken cannot be booked twice.",
                        "The workshop gets an email and sees the booking in its panel.",
                    },
                    Included = new[]
                    {
                        "Everything in a website | A custom design with your logo and colours, an enquiry form with spam protection, texts written by us, set-up for Google, email on your domain and the legal pages. | " + ServiceSlugs.Website,
                        "Up to 15 pages | A page for each service and for each area you work in.",
                        "Booking or a quote calculator | One of the two is in the price.",
                        "[Either] Booking | The customer picks a service, a day and a free hour. Both sides get an email, and one hour cannot be booked twice.",
                        "[Or] A quote calculator | The customer answers 3 to 5 questions, sees a price and sends an enquiry with it.",
                        "A panel for the owner | The list of bookings and their status, your working hours and days off, and the prices in the calculator.",
                        "Two months of hosting and support | After that {support} a month, with a backup of the database every day and up to 8 small changes a month.",
                    },
                    NotIncluded = "Also not in it: a custom logo, photography and the domain, about £10 a year in your own name.",
                    LadderNote = "Start with a website and move up within 12 months: you pay only the difference, {move-up}.",
                    StepBefore = ServiceSlugs.Website,
                    StepAfter = ServiceSlugs.CustomSystem,
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.OnlineShop,
                    Lede = "Everything in a website, plus a catalogue, a basket and card payment, and a panel where you add products and see every order.",
                    Facts = new[]
                    {
                        "Price | {price} | Fixed, in writing, before we start.",
                        "Time | 5 to 6 weeks | After we have the texts and the photos.",
                        "Support | 2 months included | Then {support} a month.",
                        "Moving up | {move-up} | From a {before} website, within 12 months.",
                    },
                    ExampleHeading = CustomerUsesIt,
                    ExampleName = "a wheel shop",
                    ExampleSteps = new[]
                    {
                        "The customer picks a set of wheels and puts it in the basket.",
                        "They pay by card and get an email with the order.",
                        "The owner sees the order in the panel and marks it as sent.",
                    },
                    Included = new[]
                    {
                        "Everything in a website | A custom design with your logo and colours, an enquiry form with spam protection, texts written by us, set-up for Google, email on your domain and the legal pages. | " + ServiceSlugs.Website,
                        "A catalogue | Categories, and a page for each product with photos, price and stock.",
                        "A basket and card payment | The customer puts products in a basket and pays by card.",
                        "Emails for every order | A confirmation to the customer and a notice to the shop.",
                        "Delivery | Up to three ways of delivery with fixed prices, for example courier and collection.",
                        "A panel for the owner | Add and change products, prices and stock, see the orders and change their status.",
                        "Your first 20 products | We enter them. You add the rest from the panel.",
                        "One hour of training | For the owner, on the panel.",
                        "Two months of hosting and support | After that {support} a month, with a backup of the database every day and up to 8 small changes a month.",
                    },
                    NotIncluded = "Also not in it: photography of the products, a custom logo, the domain, about £10 a year in your own name, and Stripe's fee on each card payment, which the shop pays.",

                    // The ladder's branch: the shop stands on the website, beside the website
                    // with booking, and leads to the same step above.
                    LadderNote = "Start with a website and move up within 12 months: you pay only the difference, {move-up}.",
                    StepBefore = ServiceSlugs.Website,
                    StepAfter = ServiceSlugs.CustomSystem,
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.BusinessOnline,
                    Lede = "For a firm that already has a website: your Google Business Profile made or tidied, email on your own domain and the legal pages. Every account is in your name.",
                    Facts = new[]
                    {
                        "Price | {price} | One price, paid once.",
                        "Time | 1 to 2 weeks | Google takes a few days to confirm the profile.",
                        "Monthly fee | None | You pay only for the domain, about £10 a year.",
                        "Towards a website | {price} off | If you take a website from us within 12 months.",
                    },
                    ExampleHeading = CustomerUsesIt,
                    ExampleName = "a hair salon",
                    ExampleSteps = new[]
                    {
                        "Someone searches Google Maps for a hair salon nearby and finds the salon, with its opening hours and photos.",
                        "They write to bookings@ on the salon's own domain. The mail arrives in the owner's usual mailbox.",
                        "The owner replies from the same address, and we have checked that the reply does not land in Spam.",
                    },
                    Included = new[]
                    {
                        "A Google profile for your firm | Made or tidied: name, services, areas, opening hours and photos.",
                        "Your domain, set up properly | If you have none, we help you buy it in your own name.",
                        "Email on your domain | Up to three addresses, for example info@ and bookings@. The mail arrives in your own mailbox and you reply from the same address. No monthly fee.",
                        "A check for Spam | We check that your mail does not land in Spam.",
                        "Three legal pages | Privacy, terms and cookies, from a template, fitted to your firm.",
                        "One page of guidance | Where everything is. Every account is in your name.",
                    },
                    NotIncluded = "Not in it: the fee for the domain, about £10 a year; a phone number; a logo and a name for the firm; monthly SEO; and legal advice. The legal pages are from a template and do not replace a solicitor.",

                    // It is inside every website, so it is no step of its own below one. A firm
                    // that buys it alone can go on to a website, and what it paid here comes off.
                    LadderNote = "Take a website from us within 12 months and the {price} comes off its price.",
                    StepAfter = ServiceSlugs.Website,
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.CustomSystem,
                    Lede = "A program built exactly around the way your firm works, for when a website with booking or an online shop is not enough. First a written description of the work, then a fixed price.",
                    Facts = new[]
                    {
                        "Price | {price} | Fixed, in writing, before we start.",
                        "First step | {description} | A written description of the work. It comes off the price if you go ahead.",
                        "Payment | In three parts | At the start, when a working version is shown, and at launch.",
                        "After launch | 30 days of fixes | We fix errors at no charge.",
                    },

                    // No one example in steps: the service is a different job for every firm,
                    // so the page shows three jobs of three sizes. Their sums are estimates
                    // for a made-up job, written as numbers; only where the first one starts is
                    // the service's own price.
                    Examples = new[]
                    {
                        "A firm that keeps its orders in Excel | One program in place of the spreadsheets: customers, orders, who did what, and a report for the month. | {price} to £8,000",
                        "A heating firm with four engineers on the road | The customer enters a postcode and sees only the days when an engineer is in that area. Each engineer opens the day's jobs on a phone and writes down what was done and the parts used. A year later the system reminds the customer that the boiler service is due. | £8,000 to £15,000",
                        "Plumbing Handyman Surrey | The whole system of a working trade business: booking, payments, invoices, the order book and all the pages. | £15,000 to £30,000",
                    },
                    Process = new[]
                    {
                        "A paid description of the work | Two or three conversations and a document: what the system will do, how the screens look, the price and the time. It costs {description}, and that comes off the price if you go ahead.",
                        "A fixed price in writing | One figure and the time it takes, before we start.",
                        "Payment in three parts | At the start, when a working version is shown, and at launch.",
                        "30 days of fixes | For 30 days after launch we fix errors at no charge.",
                    },
                    Included = new[]
                    {
                        "A database | Your customers, orders and jobs are kept in one place, not in separate files.",
                        "A panel with a login for the staff | Each person signs in and sees what their work needs.",
                        "Automated tests | Checks that run on every change, so a new function does not break an old one.",
                        "The code, handed over to you | Once it is paid, the system is yours.",
                        "Monthly support after launch | Hosting, backups and changes, {support} a month, agreed in writing together with the system. | " + ServiceSlugs.Support,
                    },
                    NotIncluded = "Not in it: anything that is not in the written description. A new request gets a price before we start it.",

                    // The top of the ladder, reached from either branch, so its note names both
                    // and no sum: the price of a system is not known before its description.
                    LadderNote = "Move up from a website with booking or an online shop within 12 months and what you paid for it comes off the price.",
                    StepBefore = ServiceSlugs.WebsiteWithBooking,
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.Support,
                    Lede = "Hosting, backups, updates and monitoring, with small changes done within two working days. Three levels, by what we look after. Stop with 30 days' notice and the site stays yours.",
                    Facts = new[]
                    {
                        "Price | {price} | A month, for a small website.",
                        "Small changes | Within 2 working days | A price, a photo, opening hours, a fix to a text.",
                        "Notice | 30 days | Paid every month, with no long contract.",
                        "If you stop | The site stays yours | We hand it over.",
                    },
                    ExampleHeading = WorksForYou,
                    ExampleName = "an electrician",
                    ExampleSteps = new[]
                    {
                        "The electrician writes on WhatsApp: \"Change my price for a fuse board check and put up these three photos.\"",
                        "Within two working days it is done.",
                        "Meanwhile the site updates and backs itself up, and if it stops working we are the first to know.",
                    },

                    // The three levels are not written here: the page lists them from their
                    // own rows, each with its price.
                    Included = new[]
                    {
                        "Small changes | A small change takes about ten minutes: a price, a photo, opening hours, a fix to a text. A new page or a new function is not a small change and has its own price.",
                        "Extra work | {hour} an hour.",
                        "The first two months | They are in the price of every website and shop we build.",
                        "Paid every month | And stopped with 30 days' notice.",
                        "If you stop | The site stays yours and we hand it over.",
                    },
                    NotIncluded = "Not in it: new pages and new functions, SEO, adverts, and fees to other firms, such as the domain and Stripe.",
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.LocalSeo,
                    Lede = "For a firm that has a website and is hard to find on Google in its own town. We do the heavy work in the first month and then keep improving it, with a report every month.",
                    Facts = new[]
                    {
                        "Price | {price} | A month, with no set-up fee.",
                        "Area | One town | And the towns next to it.",
                        "Contract | 6 months | The heavy work is done in the first month.",
                        "Report | Every month | Times shown on Google, clicks and calls.",
                    },
                    ExampleHeading = WorksForYou,
                    ExampleName = "a plumber in Woking",
                    ExampleSteps = new[]
                    {
                        "A plumber in Woking has a website but shows on the third page of Google for \"plumber Woking\".",
                        "Together, we pick the exact searches his customers type into Google, like \"boiler repair Woking\". Then we make sure his site has a proper page for each one, either by fixing an existing page or building a new one.",
                        "Every month he gets a clear update: where he ranked last month versus today, plus how many people clicked through and called. All numbers come straight from Google.",
                    },
                    Included = new[]
                    {
                        "One town and the towns next to it | With no set-up fee.",
                        "The work, month by month | Everything heavy is done in the first month.",
                        "[Month 1] The heavy work | An audit, fixed titles and descriptions, a tidy Google profile, up to 10 new pages published at once and submitted to Google, and up to 20 target searches we pick together and track each month.",
                        "[Months 2 to 6] Steady work | One post a week on the Google profile, more work on the pages that are close to the first page, and a report every month.",
                        "A contract for six months | If you stop earlier, the rest up to the sixth month is due. Everything heavy is done in the first month, so the contract is what pays for it.",
                        "No promise of a position | Nobody can honestly promise one, and we say so.",
                    },
                    NotIncluded = "Not in it: the money for adverts, and social media, which is a service of its own.",
                },
                new ServicePage
                {
                    Slug = ServiceSlugs.SocialMedia,
                    Lede = "For a local firm with no time for Facebook and Instagram: tidy pages, 8 posts every month that you approve first, and a calendar for your local groups.",
                    Facts = new[]
                    {
                        "Price | {price} | A month.",
                        "Posts | 8 a month | On Facebook and Instagram, each with a picture and text.",
                        "Local groups | Up to 20 | A calendar by day, with ready text.",
                        "Contract | At least 3 months | The pages and the plan are set up in the first.",
                    },
                    ExampleHeading = WorksForYou,
                    ExampleName = "an alloy wheel workshop",
                    ExampleSteps = new[]
                    {
                        "The wheel workshop has no time for Facebook. We tidy its pages and publish 8 posts every month.",
                        "We give it a calendar: which local groups, on which day and with what text to post an advert.",
                        "The owner only copies and posts, two minutes a day.",
                    },
                    Included = new[]
                    {
                        "8 posts every month | On the two networks, each with a picture and text. You see them beforehand and approve them.",
                        "The work, month by month | The pages and the plan for the groups are set up in the first month.",
                        "[Month 1] Set-up | Tidy Facebook and Instagram pages, and a plan for the local groups: up to 20 groups for your areas, the rules of each, a calendar by day and ready text.",
                        "[Every month] Posts and calendar | 8 posts, an updated calendar for the groups and a short report.",
                    },
                    NotIncluded = "Not in it: posting in the groups, which you do from your own profile, following the calendar; replying to comments and messages; video and photography; and paid adverts.",
                },
            };
        }

        // A list is kept as one text, a point to a line. A block the page does not have stays
        // empty.
        private static string Lines(string[] points)
        {
            return points == null ? null : string.Join("\n", points);
        }

        private static Service Step(Dictionary<string, Service> services, string slug)
        {
            return slug != null && services.TryGetValue(slug, out Service step) ? step : null;
        }

        // The texts of one service's page, as this file holds them.
        internal sealed class ServicePage
        {
            public string Slug { get; set; }

            public string Lede { get; set; }

            public string[] Facts { get; set; }

            public string ExampleHeading { get; set; }

            public string ExampleName { get; set; }

            public string[] ExampleSteps { get; set; }

            public string[] Examples { get; set; }

            public string[] Process { get; set; }

            public string[] Included { get; set; }

            public string NotIncluded { get; set; }

            public string LadderNote { get; set; }

            // The slugs of its two neighbours on the ladder.
            public string StepBefore { get; set; }

            public string StepAfter { get; set; }
        }
    }
}
