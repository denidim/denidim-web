namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    // The page of a review's form, for a new review and for one that is there.
    public class ReviewFormPageViewModel
    {
        // Where the form is sent: the address of a new review, or the review's own.
        public string Address { get; set; }

        // The page that asks before the review is deleted. Empty for a new review.
        public string DeleteAddress { get; set; }

        public ReviewInputModel Form { get; set; }

        public ReviewChoicesViewModel Choices { get; set; }
    }
}
