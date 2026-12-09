namespace DenidimWeb.Services.Data.Places
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;

    using DenidimWeb.Data.Models;

    // When a place has a page: it is shown, it has a lede, and it has at least one piece of
    // real local proof — a visible project built there, a visible review from there, or local
    // points written specifically for that place.
    //
    // A town or county page with no local proof would be a doorway page written only to rank.
    public static class PlacePageRule
    {
        public static Expression<Func<Place, bool>> HasPage { get; } = x =>
            x.IsVisible
            && !string.IsNullOrEmpty(x.Lede)
            && (x.PortfolioProjects.Any(project => project.IsVisible)
                || x.Reviews.Any(review => review.IsVisible)
                || !string.IsNullOrEmpty(x.LocalPoints));
    }
}
