namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    using System.Collections.Generic;

    // The admin panel's list of reviews, shown and hidden, the newest first.
    public class ReviewListViewModel
    {
        // The line under the heading: how many there are, or that there are none.
        public string Summary { get; set; }

        public IReadOnlyList<ReviewRowViewModel> Rows { get; set; }

        // A line carried across the redirect after a review was saved, shown, hidden or deleted.
        // Empty otherwise.
        public string Notice { get; set; }
    }
}
