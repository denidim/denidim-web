namespace DenidimWeb.Web.Tests
{
    using DenidimWeb.Web.ViewModels.Seo;

    using Xunit;

    public class SitemapAddressesTests
    {
        // The pages that are one of their kind come first, then each page kept in the database,
        // at the address its links use.
        [Fact]
        public void EachPageIsListedAtTheAddressItsLinksUse()
        {
            Assert.Equal(
                new[]
                {
                    "/",
                    "/services",
                    "/pricing",
                    "/work",
                    "/about",
                    "/how-it-works",
                    "/faq",
                    "/terms",
                    "/privacy",
                    "/cookies",
                    "/free-homepage-design",
                    "/contact",
                    "/services/online-shop",
                    "/websites-for/garages",
                    "/work/three-ramps-garage",
                    "/web-design/surrey",
                },
                SitemapAddresses.Of(Pages(hasReviews: false)));
        }

        // The page of reviews answers "not found" until a review is shown, so it is listed only
        // from then on.
        [Fact]
        public void TheReviewsAreListedOnlyWhileTheirPageIsOpen()
        {
            Assert.DoesNotContain("/reviews", SitemapAddresses.Of(Pages(hasReviews: false)));
            Assert.Contains("/reviews", SitemapAddresses.Of(Pages(hasReviews: true)));
        }

        private static SitemapViewModel Pages(bool hasReviews)
        {
            return new SitemapViewModel
            {
                Services = new[] { "online-shop" },
                Sectors = new[] { "garages" },
                Examples = new[] { "three-ramps-garage" },
                Places = new[] { "surrey" },
                HasReviews = hasReviews,
            };
        }
    }
}
