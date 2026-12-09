namespace DenidimWeb.Web.ViewModels.Faq
{
    using System.Collections.Generic;

    public class FaqGroupViewModel
    {
        public string Heading { get; set; }

        public string ServiceSlug { get; set; }

        public IReadOnlyList<FaqItemViewModel> Items { get; set; }
    }
}
