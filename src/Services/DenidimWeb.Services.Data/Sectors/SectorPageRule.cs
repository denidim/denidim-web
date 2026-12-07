namespace DenidimWeb.Services.Data.Sectors
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;

    using DenidimWeb.Data.Models;

    // When a kind of business has a page: it is shown, it has a lede, and at least one example
    // site that is shown stands under it.
    //
    // A page for a kind with no example to show would be a page written only to be found, the
    // kind a search engine calls a doorway page. So a kind that fails the rule answers "not
    // found" and stands in no list: not the footer's, not the line of kinds on the list of
    // examples, not the line on a service's page. The rule is written once, here, as a query
    // the database runs, and each of those asks it.
    public static class SectorPageRule
    {
        public static Expression<Func<Sector, bool>> HasPage { get; } = x =>
            x.IsVisible
            && !string.IsNullOrEmpty(x.Lede)
            && x.PortfolioProjects.Any(project => project.IsVisible);
    }
}
