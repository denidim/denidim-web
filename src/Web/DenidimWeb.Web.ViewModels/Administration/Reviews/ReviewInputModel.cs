namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using static DenidimWeb.Common.ReviewRules;

    // What the panel's form of a review takes, for a new review and for one that is there. The
    // limits and the messages are the review's own (ReviewRules). The name is not held to
    // letters only, as the enquiry forms' is: a review is signed as the customer signs it, and
    // "Sarah K." has a full stop.
    //
    // The service, the example and the place each post the slug of their row, a word that does
    // not change, and each may stay empty. Whether that row is there is the service's check.
    public class ReviewInputModel
    {
        [Required(ErrorMessage = AuthorNameRequiredMessage)]
        [MaxLength(AuthorNameMaxLength, ErrorMessage = TooLongMessage)]
        public string AuthorName { get; set; }

        [Required(ErrorMessage = TownRequiredMessage)]
        [MaxLength(TownMaxLength, ErrorMessage = TooLongMessage)]
        public string Town { get; set; }

        [Required(ErrorMessage = JobRequiredMessage)]
        [MaxLength(JobMaxLength, ErrorMessage = TooLongMessage)]
        public string Job { get; set; }

        [Required(ErrorMessage = TextRequiredMessage)]
        [MaxLength(TextMaxLength, ErrorMessage = TooLongMessage)]
        public string Text { get; set; }

        // Empty until a day is given, so that a form sent without one gets the review's own
        // message and not the framework's.
        [Required(ErrorMessage = GivenOnRequiredMessage)]
        public DateOnly? GivenOn { get; set; }

        public bool IsVisible { get; set; }

        public string ServiceSlug { get; set; }

        public string ExampleSlug { get; set; }

        public string PlaceSlug { get; set; }
    }
}
