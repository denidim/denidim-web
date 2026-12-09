namespace DenidimWeb.Services.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Services;

    // A text kept in the database does not name one of our prices as a number. Where the price
    // belongs it carries a mark, such as {price}, and the page writes the price there. The
    // number is then in one place, the row it is the price of, and a price changed in the admin
    // panel changes in every sentence at once.
    public static class PriceMarks
    {
        // The service's own price, as a page writes it: "from £2,500".
        public const string Price = "{price}";

        // A month of the support that looks after what the service builds: "£80".
        public const string Support = "{support}";

        // The price of the step before it on the ladder: "£750".
        public const string Before = "{before}";

        // What moving up from that step costs, the difference between the two: "£1,750".
        public const string MoveUp = "{move-up}";

        // The written description of the work, for a service that is sold by one: "£500".
        public const string Description = "{description}";

        // An hour of work outside a service that is charged by the month: "£60".
        public const string Hour = "{hour}";

        // Site-wide service prices for pages that name several services (FAQ, Terms, About).
        public const string Website = "{website}";

        public const string WebsiteInThree = "{website-in-three}";

        public const string Booking = "{booking}";

        public const string Shop = "{shop}";

        public const string System = "{system}";

        public const string BusinessOnline = "{business-online}";

        public const string MoveUpBooking = "{move-up-booking}";

        public const string Seo = "{seo}";

        public const string Social = "{social}";

        // What a mark looks like, whether or not it is one of those above.
        private static readonly Regex Shape = new Regex("\\{[a-z-]+\\}", RegexOptions.Compiled);

        // Builds the site-wide marks from the services' prices. Null values are left out so
        // missing optional prices leave their mark untouched rather than blanking it.
        public static Dictionary<string, string> From(ServicePricesViewModel prices)
        {
            var marks = new Dictionary<string, string>();
            if (prices == null)
            {
                return marks;
            }

            AddIfSet(marks, Website, prices.Website);
            AddIfSet(marks, WebsiteInThree, prices.WebsiteInThree);
            AddIfSet(marks, Booking, prices.WebsiteWithBooking);
            AddIfSet(marks, Shop, prices.OnlineShop);
            AddIfSet(marks, System, prices.CustomSystem);
            AddIfSet(marks, BusinessOnline, prices.BusinessOnline);
            AddIfSet(marks, MoveUpBooking, prices.MoveUpToBooking);
            AddIfSet(marks, Support, prices.Support);
            AddIfSet(marks, Seo, prices.LocalSeo);
            AddIfSet(marks, Social, prices.SocialMedia);
            AddIfSet(marks, Description, prices.Description);
            AddIfSet(marks, Hour, prices.Hour);

            return marks;
        }

        // The price each mark stands for in a text about one service: on the service's own
        // page, and in a question tied to it. Worked out here and nowhere else, so that a mark
        // means the same price wherever the text stands. A mark the service has no price for
        // is not in the list, and stays in the text as it is.
        //
        // The level of support and the step before are read with the service by whoever asks.
        // One that was not read counts as none.
        public static Dictionary<string, string> Of(Service service)
        {
            var marks = new Dictionary<string, string>
            {
                [Price] = PriceText.Of(service.Price, service.IsPriceFrom),
            };

            if (service.SupportLevel != null)
            {
                marks[Support] = PriceText.Of(service.SupportLevel.Price, service.SupportLevel.IsPriceFrom);
            }

            if (service.DescriptionPrice != null)
            {
                marks[Description] = PriceText.Pounds(service.DescriptionPrice.Value);
            }

            if (service.HourPrice != null)
            {
                marks[Hour] = PriceText.Pounds(service.HourPrice.Value);
            }

            if (service.StepBefore != null)
            {
                marks[Before] = PriceText.Pounds(service.StepBefore.Price);

                // Moving up costs the difference: the customer has already paid for the step
                // before.
                marks[MoveUp] = PriceText.Pounds(service.Price - service.StepBefore.Price);
            }

            return marks;
        }

        // Writes each price over its mark. A mark there is no price for is left as it is: a
        // page that shows "{support}" is plainly wrong and is put right in a minute, where a
        // page that failed would be down for every visitor.
        public static string Fill(string text, IReadOnlyDictionary<string, string> prices)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            foreach (KeyValuePair<string, string> price in prices)
            {
                text = text.Replace(price.Key, price.Value, StringComparison.Ordinal);
            }

            return text;
        }

        // The marks that are in a text. After Fill, these are the ones it had no price for:
        // a mark that was mistyped, or one the service cannot have.
        public static IReadOnlyList<string> In(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Array.Empty<string>();
            }

            return Shape.Matches(text).Select(x => x.Value).Distinct().ToList();
        }

        private static void AddIfSet(Dictionary<string, string> marks, string key, string value)
        {
            if (value != null)
            {
                marks[key] = value;
            }
        }
    }
}
