namespace DenidimWeb.Web.ViewModels.Enquiries
{
    using System.Collections.Generic;

    // Everything the page of the free homepage concept shows that is not written in the page
    // itself. Its words are in its view.
    public class ConceptPageViewModel
    {
        // The title and the description a search engine shows for the page.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // The price of a website as a sentence names it ("£750"). The line under the head and
        // the last point of "How it goes" say what a finished website costs.
        public string WebsitePrice { get; set; }

        // What stands in the fields: empty when the page opens, as typed when the form comes
        // back wrong.
        public ConceptInputModel Form { get; set; }

        // The answers of "How did you hear about us?", in the order the list offers them.
        public IReadOnlyList<HeardAboutChoiceViewModel> HeardAboutChoices { get; set; }

        // The form was sent: the thanks stands where the form stood.
        public bool Sent { get; set; }

        // What stopped a form that was filled in right, said at its top, or null.
        public string Problem { get; set; }
    }
}
