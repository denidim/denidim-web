namespace DenidimWeb.Web.ViewModels.Reviews
{
    using System.Collections.Generic;

    public class ReviewsPageViewModel
    {
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        public IReadOnlyList<ReviewCardViewModel> Reviews { get; set; }

        public CallViewModel Call { get; set; }
    }
}
