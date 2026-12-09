namespace DenidimWeb.Web.ViewModels.Reviews
{
    public class ReviewCardViewModel
    {
        public string AuthorName { get; set; }

        public string Town { get; set; }

        public string Job { get; set; }

        public string Text { get; set; }

        public string GivenOnText { get; set; }

        public PageLinkViewModel Service { get; set; }

        public PageLinkViewModel Project { get; set; }

        public PageLinkViewModel Place { get; set; }
    }
}
