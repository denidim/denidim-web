namespace DenidimWeb.Services.Data.Services
{
    using System;
    using System.Linq.Expressions;

    using DenidimWeb.Data.Models;

    // When a service has a page: it is shown, it is not deleted, and it has a lede. A service
    // with no lede has its row for the lists, and the texts of its page are still to be written:
    // its address answers "not found".
    //
    // A link to a service's page asks this rule, wherever it stands: the page itself, a group
    // of questions on /faq, the card of a review. Written in three places, the three had
    // drifted apart. It is a query the database runs, and the same rule for a row already read.
    public static class ServicePageRule
    {
        private static readonly Expression<Func<Service, bool>> Rule = x =>
            x.IsVisible
            && !x.IsDeleted
            && !string.IsNullOrEmpty(x.Lede);

        // The rule made into code once, for a row that is already read. It comes after the
        // rule itself: the fields are set in the order they are written.
        private static readonly Func<Service, bool> Check = Rule.Compile();

        public static Expression<Func<Service, bool>> HasPage => Rule;

        // The rule for a service that is already read. None has no page.
        public static bool Allows(Service service)
        {
            return service != null && Check(service);
        }
    }
}
