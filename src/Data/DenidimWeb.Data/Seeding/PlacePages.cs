namespace DenidimWeb.Data.Seeding
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;

    // The texts of the pages for places. They are not a seeder of their own: PlacesSeeder adds a
    // place together with its page.
    //
    // A text names our price by its mark, {price}, never as a number: the page writes there the
    // price of the service the place starts with.
    internal static class PlacePages
    {
        internal static IReadOnlyList<PlacePage> All()
        {
            return new[]
            {
                new PlacePage
                {
                    Slug = PlaceSlugs.Surrey,
                    Lede = "Custom websites, online booking systems and shops for trades and small businesses across Surrey. Pay once, own everything outright, and talk directly to the developer who builds it.",
                    LocalHeading = "Built for Surrey businesses, proven here.",
                    LocalPoints = new[]
                    {
                        "In daily use in Surrey | We built Plumbing Handyman Surrey from zero: instant quotes, online booking, card payments, invoices and an order book, all running live for local customers every day.",
                        "Local searches, not generic pages | Someone searching in Guildford, Epsom, Woking or Kingston usually taps the first clear, fast site on their phone. We structure your pages around the towns and jobs you actually want.",
                        "Face to face or by phone | Being based in Surrey means we can talk through your site over a coffee or on a quick call, with no account managers and no overseas ticket queues.",
                        "Pay once, no monthly trap | Many local firms are stuck paying every month for a template they lose if they stop. Here you pay once and own the code, the domain and the content.",
                    },
                },
            };
        }

        // The texts of one place's page, as this file holds them.
        internal sealed class PlacePage
        {
            public string Slug { get; set; }

            public string Lede { get; set; }

            public string LocalHeading { get; set; }

            public string[] LocalPoints { get; set; }

            // Puts the texts into the place's blocks, one column each. A list is kept as one
            // text, a point to a line.
            public void WriteTextsTo(Place place)
            {
                place.Lede = this.Lede;
                place.LocalHeading = this.LocalHeading;
                place.LocalPoints = this.LocalPoints == null ? null : string.Join("\n", this.LocalPoints);
            }
        }
    }
}
