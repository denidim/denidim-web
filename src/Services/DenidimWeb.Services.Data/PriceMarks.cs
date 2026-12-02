namespace DenidimWeb.Services.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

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

        // What a mark looks like, whether or not it is one of those above.
        private static readonly Regex Shape = new Regex("\\{[a-z-]+\\}", RegexOptions.Compiled);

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
    }
}
