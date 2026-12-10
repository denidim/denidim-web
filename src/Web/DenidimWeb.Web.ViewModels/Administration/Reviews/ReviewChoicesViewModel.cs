namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    using System.Collections.Generic;

    // What a review can be tied to, each list in the order of its names. A hidden row is among
    // them: the public pages link only to a row they show, so a tie to a hidden example waits
    // until the example is shown.
    public class ReviewChoicesViewModel
    {
        public IReadOnlyList<ReviewChoiceViewModel> Services { get; set; }

        public IReadOnlyList<ReviewChoiceViewModel> Examples { get; set; }

        public IReadOnlyList<ReviewChoiceViewModel> Places { get; set; }
    }
}
