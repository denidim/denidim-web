namespace DenidimWeb.Web.ViewModels.Faq
{
    using System.Collections.Generic;

    public class FaqPageViewModel
    {
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        public IReadOnlyList<FaqGroupViewModel> Groups { get; set; }

        public CallViewModel Call { get; set; }
    }
}
