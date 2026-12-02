namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Text.RegularExpressions;

    using Xunit;

    // Cuts one piece out of a page a test has fetched, so the test looks at the header or the
    // footer and not at the whole page.
    internal static class PageParts
    {
        // The piece between the opening and the closing tag of the first such element, read as
        // a browser reads it: the page writes the "+" of a phone number as a code.
        public static string Of(string html, string element)
        {
            Match part = Regex.Match(html, "<" + element + "[ >].*?</" + element + ">", RegexOptions.Singleline);
            Assert.True(part.Success, "The page has no <" + element + ">.");

            return WebUtility.HtmlDecode(part.Value);
        }
    }
}
