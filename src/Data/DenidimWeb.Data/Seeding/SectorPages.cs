namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;

    // The texts of the pages of the kinds of business. They are not a seeder of their own:
    // SectorsSeeder adds a kind together with its page.
    //
    // A text names our price by its mark, {price}, never as a number: the page writes there the
    // price of the service the kind starts with. A price with a pound sign in these texts is
    // somebody else's, such as what a tradesman charges for a call-out.
    internal static class SectorPages
    {
        internal static IReadOnlyList<SectorPage> All()
        {
            return new[]
            {
                new SectorPage
                {
                    Slug = SectorSlugs.Tradesmen,
                    Lede = "A website for your trade {price}, with your services, your prices and your area on it, and a button that rings your phone. You pay for it once and it's yours: the code, the domain and the content.",
                    NeedsHeading = "What a tradesman's website has to do.",
                    Needs = new[]
                    {
                        "Say what you do and where, in the first screen | Someone with a leak looks for ten seconds. Your trade, your towns and your phone number are the first things they see, on a phone.",
                        "Ring you with one tap | Plenty of people who find a tradesman on their phone would rather call than fill in a form. The call button stays on the screen, and so does WhatsApp if you use it.",
                        "Show prices, or at least where they start | People move on from a site that hides the price. Even \"from £80 for a call-out\" saves you the calls from people who were never going to book.",
                        "Have a page for each job and each town | That's the page Google can show when someone types \"boiler repair Woking\". One page that lists everything answers none of those searches.",
                        "Take bookings while you're on a job | When you're ready for it, customers pick a day and a free hour themselves and you get an email. You stop losing the ones who rang while your hands were full.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.Plumbers,
                    Lede = "We built the website and the booking system of a working plumbing firm in Surrey, and it's in use every day. So we know what a plumber's site has to do. Yours starts {price}, and it's yours once it's paid.",
                    NeedsHeading = "What a plumber's website has to do.",
                    Needs = new[]
                    {
                        "Make the emergency number impossible to miss | A burst pipe doesn't read your About page. The number sits at the top of every page and rings with one tap.",
                        "Keep the urgent jobs apart from the planned ones | A leak today and a new bathroom next month are two different customers. Each gets its own page, with its own price and its own next step.",
                        "Show your Gas Safe number where people look for it | Anyone who lets you near their boiler will look for it. It goes on every heating page, next to the price.",
                        "Give a price before the visit | A fixed price for the common jobs, such as a tap, a toilet or a boiler service, lets the customer say yes without ringing three firms.",
                        "Bring the boiler services back every year | A reminder by email when the service is due again fills your quiet months with customers you already have.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.Garages,
                    Lede = "Your customers want two things from your site: what it costs and when you can take the car. Give them both and they book without ringing. A garage website with booking starts {price}, and it's yours once it's paid, not rented by the month.",
                    NeedsHeading = "What a garage's website has to do.",
                    Needs = new[]
                    {
                        "Show a fixed price for each job | An MOT, a service by the size of the engine, a brake check. A price in pounds with the VAT in it, so nobody has to ring round.",
                        "Take the booking, day and night | The customer picks the job, then a day and a free hour for an MOT, or a day to leave the car for a service. You get an email, and the bay isn't booked twice.",
                        "Keep the MOT date | They put in the date the MOT runs out and the calendar shows which days keep it. It's a question you answer on the phone every week.",
                        "Say what the warning light means | A page where they tap the light that's on and read, in plain words, whether to stop the car or book a check.",
                        "Tell them how to get home | Where you are, how far the station is, when to drop the car off and when to collect it.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.CarpetCleaners,
                    Lede = "The first thing people ask a carpet cleaner is the price, and plenty of sites make them ring to get it. Yours can give it on the spot. A website for your firm starts {price}, and it's yours once it's paid.",
                    NeedsHeading = "What a carpet cleaner's website has to do.",
                    Needs = new[]
                    {
                        "Give the price without a phone call | The customer taps in the rooms, the sofa and the rug, and the total adds up as they go. By the time they reach you, they've already seen the price.",
                        "Show before and after | A grey hallway next to the same hallway clean says more than any paragraph. Your own photos, from your own jobs.",
                        "Name the towns you cover | A page for each area, so that someone in the next town along knows you'll come, and Google knows it too.",
                        "Let people book the hour themselves | They pick a day and a free slot that fits the length of the job. You get an email, and the same hour can't be booked twice.",
                        "Answer the questions you get every week | How long does it take to dry? Do I need to move the furniture? Do you do end of tenancy? Answered once on the site, not every evening on the phone.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.Salons,
                    Lede = "Instagram shows your work, but it doesn't show your prices, your hours or how to find you. A website does, and Google can show it when someone looks for a salon nearby. Yours starts {price}, and it's yours once it's paid.",
                    NeedsHeading = "What a salon's website has to do.",
                    Needs = new[]
                    {
                        "Put the treatments and prices on one page | It's the page people open first. Every treatment with its price and how long it takes, so nobody has to message you to ask.",
                        "Show your own work | A gallery of nails and treatments you've done, not stock photos. It's what people judge you on.",
                        "Say what to know before the appointment | Where to park, whether to take off old gel first, what happens if they're late. It saves you typing the same message every day.",
                        "Make it easy to ask for a slot | A short form, or a tap to WhatsApp, with the treatment already filled in. When you're ready, clients can pick a free hour themselves.",
                        "Look like you | The colours and the feel of your own room, not a template the salon down the road has too.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.Shops,
                    Lede = "If you already sell over a counter, on a market stall or through a marketplace, a shop of your own means you keep the customer and no marketplace takes a cut of the sale. Yours starts {price}, and it's yours once it's paid.",
                    NeedsHeading = "What a shop's website has to do.",
                    Needs = new[]
                    {
                        "Help people find the right thing fast | A list that narrows by what matters in your trade: the car it fits, the size, the colour, the price. Nobody scrolls through two hundred products.",
                        "Show the stock honestly | In stock, two left, sold out. People forgive \"sold out\". They don't forgive an order you can't send.",
                        "Keep the basket simple | Add, change the number, see the delivery and the total, pay. No account to open first and no surprise at the end.",
                        "Take the card safely | The card is typed on the payment company's page, never on your site. You get the order by email and see it in your panel.",
                        "Let you run it without us | You add products, change prices and mark orders as sent from your own panel. We show you how in an hour.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.Artists,
                    Lede = "Your work deserves better than a row of thumbnails on someone else's platform. On your own site each piece gets room, a story and a price, and the buyer deals with you. A portfolio starts {price}. A shop that takes the payment is the step up, and both prices are further down this page.",
                    NeedsHeading = "What an artist's website has to do.",
                    Needs = new[]
                    {
                        "Give every piece its own page | A large photo, the size, the materials, how it was made and what it costs. That's the page you send to someone who asks.",
                        "Sell a one-off once | A piece that exists once goes into one basket. When it's sold the page says so and stays up, because sold work shows that people buy.",
                        "Make commissions easy to ask for | The larger sums often start with \"could you make one like this for me?\". A page that says what you take on, roughly what it costs and how long it takes, with a form at the end.",
                        "Let the colours be true | Photos kept sharp and quick to load, on a plain background that doesn't fight the work.",
                        "Tell people who made it | A short page about you and how you work. People who buy handmade things want to know whose hands made them.",
                    },
                },
                new SectorPage
                {
                    Slug = SectorSlugs.Consultancies,
                    Lede = "A consultancy sells trust before anyone has met you, and your website is where a client's team checks you out. It has to look like the fees you charge. Yours starts {price}, and it's yours once it's paid.",
                    NeedsHeading = "What a consultancy's website has to do.",
                    Needs = new[]
                    {
                        "Show the work, one project at a time | A page for each project: what the client needed, what you did and what came of it. The client is named only as far as they allow.",
                        "Put the people forward | Clients buy the partners' years, not a logo. Each partner gets a face, a background and the projects they led.",
                        "Explain how you work and where the fees start | The stages of a job and what the first one costs. It filters out the enquiries that were never going to fit.",
                        "Look the part | Type, space and pictures at the level of the rooms you work in. This is where a template shows.",
                        "Make the first step small | One short form that goes to a partner's inbox, and a phone number a person answers.",
                    },
                },
            };
        }

        // The texts of one kind's page, as this file holds them.
        internal sealed class SectorPage
        {
            public string Slug { get; set; }

            public string Lede { get; set; }

            public string NeedsHeading { get; set; }

            public string[] Needs { get; set; }

            // Puts the texts into the kind's blocks, one column each. A list is kept as one
            // text, a point to a line.
            public void WriteTextsTo(Sector sector)
            {
                sector.Lede = this.Lede;
                sector.NeedsHeading = this.NeedsHeading;
                sector.Needs = this.Needs == null ? null : string.Join("\n", this.Needs);
            }
        }
    }
}
