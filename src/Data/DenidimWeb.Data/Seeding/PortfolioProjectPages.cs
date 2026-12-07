namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;

    // The texts of the pages of the example sites. They are not a seeder of their own:
    // PortfolioProjectsSeeder adds an example together with its page.
    //
    // A text names our price by its mark, {price}, never as a number: the page writes there
    // what a site like the example costs, its service and its add-ons added up.
    internal static class PortfolioProjectPages
    {
        // The line that stands in the list of each example built and measured by us.
        private const string BuiltToBeQuick = "Built to be quick | In our tests it scores 97 or more out of 100 on Google's speed test on a phone.";

        // The line that names the price of an example with one service and no add-on.
        private const string SiteLikeThis = "A site like this one starts {price}.";

        // A card payment is never taken on the site itself.
        private const string CardPayment = "Card payment | On the payment company's page, never on your site.";

        // The diary of an example with booking keeps nothing, so it says what a real one does.
        private const string DiaryHoldsTheHour = "A diary that holds the hour | Here two people can pick the same slot, because an example saves nothing. On your site a booked hour is taken, and both of you get an email.";

        internal static IReadOnlyList<ProjectPage> All()
        {
            return new[]
            {
                new ProjectPage
                {
                    Slug = "plumbing-handyman-surrey",
                    Lede = "This one isn't an example. It's the website and the whole back office of a working plumbing and handyman firm in Surrey, and it's in use every day. We built all of it, and we still look after it.",
                    PriceNote = "Custom systems start {price}. One of this size costs a good deal more, and the page of the service says roughly how much.",
                    Does = new[]
                    {
                        "A price before the visit | The customer picks the job and answers a few questions, and the site gives a price there and then.",
                        "A day and an hour, booked online | They choose a free slot themselves. The diary knows the working hours and the days off, and one hour is never given twice.",
                        "Card payment | Paid online, on the payment company's page.",
                        "Invoices | Made and sent by the system, so nobody types one at night.",
                        "An order book | Every job from booked to done and paid, in one list the office works from.",
                        "A page for each service and each town | Written one by one. They are what brings the firm its searches on Google.",
                        "A panel for the staff | Prices, hours, areas and pages are changed there, without a developer.",
                    },
                },
                new ProjectPage
                {
                    Slug = "pitch-circle-wheels",
                    Lede = "A shop for alloy wheels, invented by us to show an online shop for a trade where fit matters. Pick your car and the list shows only the sets that go on it.",
                    TryThis = "Try a set of wheels on the car on the home page. Then add one to the basket from the list and watch it roll there.",
                    PriceNote = SiteLikeThis,
                    Does = new[]
                    {
                        "Find by car | Choose the make and the model and the catalogue narrows to the sets that fit. Size, finish and price narrow it further.",
                        "A page for each set | The photos, the sizes, what's in stock and which cars it fits.",
                        "Try them on | A car drawn on the home page wears the wheels you tap, in the size you pick.",
                        "A basket that adds up | Change the number in the basket, choose the delivery at the checkout and see the total. The sum is worked out on the server, never in the browser.",
                        "An order that stops before the card | An example takes no payment, and its last step says so.",
                        BuiltToBeQuick,
                    },
                    WhenYours = new[]
                    {
                        "Your products and your stock | We enter your first 20 products. You add the rest from your own panel.",
                        CardPayment,
                        "The last set is sold once | A set is held from the order until it's paid for, so two people can't buy the same one.",
                        "Orders in a panel | You see each order as it comes in and mark it as sent.",
                    },
                },
                new ProjectPage
                {
                    Slug = "deyana-art",
                    Lede = "A maker who paints silk scarves and cards and decorates trays and boxes, invented by us to show a shop for one-off work. A piece goes into one basket, and when it's sold its page stays up and says so.",
                    TryThis = "Paint the poppy on the home page: touch a petal and watch the dye run.",
                    PriceNote = SiteLikeThis,
                    Does = new[]
                    {
                        "A page for every piece | The size and the price, and for a scarf the silk and the dyes, with room for the photos.",
                        "Sold means sold, and still on show | A piece made once is bought once. After that its page says where it went and offers one like it by commission.",
                        "Lists that narrow by colour | Pick a dye and see what's painted in it, with the sold pieces or without them.",
                        "Commissions | What she takes on, roughly what it costs and how long it takes, with a form at the end.",
                        "Paint one yourself | A square of silk on the home page that the visitor paints. It ends with a button that asks for a scarf in those colours.",
                        BuiltToBeQuick,
                    },
                    WhenYours = new[]
                    {
                        "Your pieces, from your own panel | You add a piece, give it its photos and mark it sold. We enter your first 20.",
                        CardPayment,
                        "A piece is held until it's paid for | So a piece that exists once is sold once.",
                    },
                },
                new ProjectPage
                {
                    Slug = "three-ramps-garage",
                    Lede = "A garage with three ramps in south-west London, invented by us to show what a garage's website can do. The price of every job is on the page, and the customer books the MOT or the service without ringing.",
                    TryThis = "Find \"Which light is on?\" on the home page and tap a light on the dashboard.",
                    PriceNote = SiteLikeThis,
                    Does = new[]
                    {
                        "A fixed price for each job | Seven jobs, with the VAT in the price, and the services priced by the size of the engine. The customer answers one question and sees pounds, not \"call for a quote\".",
                        "Two kinds of booking | An MOT, a brake check or an air-con regas takes a free hour in the bay. A service is a day: three times to drop the car off in the morning, and it's collected by half past five.",
                        "The days that keep the MOT date | Put in the date the MOT runs out and the calendar marks the days that keep it.",
                        "Which light is on? | Ten dashboard lights. Tap the one that's lit and read what it means and what to do about it.",
                        "A page for each kind of work and each area | Fifteen pages in all, with each neighbouring district on a page of its own.",
                        BuiltToBeQuick,
                    },
                    WhenYours = new[]
                    {
                        "Your name, your prices, your hours | We write the pages from your answers and use your own photos.",
                        DiaryHoldsTheHour,
                        "A panel for you | The list of bookings, your working week, your days off and your prices, changed without us.",
                        "What you can add | Card payment to hold the hour, a reminder by email before the next MOT, a calendar of its own for a courtesy car. Each has its price on the price list.",
                    },
                },
                new ProjectPage
                {
                    Slug = "brightpile-carpet-cleaning",
                    Lede = "A one-man carpet cleaning firm in Dorking, invented by us to show a website that gives the price and takes the booking. Nobody has to ring for a quote.",
                    TryThis = "Wipe the grey carpet on the home page clean with your finger, then tap in your rooms and watch the price add up.",
                    PriceNote = SiteLikeThis,
                    Does = new[]
                    {
                        "The price, room by room | Tap a plus for each room, sofa or rug and a receipt writes itself, with the total at the bottom.",
                        "A day and a free hour | The calendar offers only the hours that fit the length of the job and end before closing time.",
                        "A page for each service and each area | Carpets, sofas, rugs and end of tenancy, and the towns around Dorking: thirteen pages in all.",
                        "Reviews and questions | What people ask before they book, answered on the page.",
                        BuiltToBeQuick,
                    },
                    WhenYours = new[]
                    {
                        "Your name, your prices, your towns | We write the pages from your answers and use your own photos.",
                        DiaryHoldsTheHour,
                        "A panel for you | The list of bookings, your working week, your days off and the prices in the calculator, changed without us.",
                        "What you can add | Card payment to hold the hour, invoices sent by email, a calendar for each member of staff. Each has its price on the price list.",
                    },
                },
                new ProjectPage
                {
                    Slug = "zorie-immersive-studio",
                    Lede = "A consultancy that plans studios, media rooms and presentation theatres for large firms, invented by us to show a website for expensive work. It has no booking and no basket. It has to look right, and every page does one thing well.",
                    TryThis = "Light the stage on the home page. There are three lamps and a riddle.",
                    PriceNote = "A site like this one, with its six extra pages, starts {price}.",
                    Does = new[]
                    {
                        "A page for each project | Six projects, each with what the client needed, what was built and a drawing of the room to scale.",
                        "The partners and their years | Four partners, each with a background. The years are worked out from the current year, so the page never goes out of date.",
                        "How the work goes and where the fees start | The stages of a project, with the first fee named.",
                        "A moment on every page | A stage to light, a corridor of projects that light as you pass, a lift's dial that turns to each kind of room.",
                        "One form | It goes to the partners' inbox and is kept nowhere else.",
                        BuiltToBeQuick,
                    },
                    WhenYours = new[]
                    {
                        "Your projects and your people | We write the pages from your answers and use your own pictures.",
                        "Six extra pages | A website has six pages in its price. This one has twelve, and each extra page has its price on the price list.",
                        "Nothing to log in to | A site like this needs no panel. If one day you'd rather add projects yourself, that is built then.",
                    },
                },
                new ProjectPage
                {
                    Slug = "topcoat-and-tea",
                    Lede = "A nail salon run from a room at home, invented by us to show the smallest website we build. Six pages, done properly.",
                    TryThis = "Tap a polish shade on the home page and watch it go on the nails.",
                    PriceNote = SiteLikeThis,
                    Does = new[]
                    {
                        "Treatments and prices on one page | Each treatment with its price, and most with how long it takes.",
                        "A gallery | The work, in photos that load quickly on a phone.",
                        "Before your appointment | Parking, old gel, being late: the messages she would otherwise type every day.",
                        "The shade picker | Six shades. Tap one and it goes on the nails in the photo and colours the page.",
                        "A form that carries the shade | The shade you tapped arrives with your message.",
                        BuiltToBeQuick,
                    },
                    WhenYours = new[]
                    {
                        "Your treatments, your prices, your photos | We write the pages from your answers to a short questionnaire.",
                        "Your enquiries by email | The form sends you an email. Nothing a client types is kept on the site.",
                        "Email on your domain and the legal pages | They are in the price of every website.",
                    },
                },
            };
        }

        // The texts of one example's page, as this file holds them.
        internal sealed class ProjectPage
        {
            public string Slug { get; set; }

            public string Lede { get; set; }

            public string TryThis { get; set; }

            public string[] Does { get; set; }

            public string[] WhenYours { get; set; }

            public string PriceNote { get; set; }

            // Puts the texts into the example's blocks, one column each. A block the page does
            // not have stays empty.
            public void WriteTextsTo(PortfolioProject project)
            {
                project.Lede = this.Lede;
                project.TryThis = this.TryThis;
                project.Does = Lines(this.Does);
                project.WhenYours = Lines(this.WhenYours);
                project.PriceNote = this.PriceNote;
            }

            // A list is kept as one text, a point to a line.
            private static string Lines(string[] points)
            {
                return points == null ? null : string.Join("\n", points);
            }
        }
    }
}
