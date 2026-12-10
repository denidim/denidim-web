namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    // One row a review can be tied to, a service, an example or a place: the word its choice
    // posts, and the name it shows.
    public class ReviewChoiceViewModel
    {
        public string Slug { get; set; }

        public string Name { get; set; }
    }
}
