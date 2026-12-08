namespace DenidimWeb.Web.ViewModels.Enquiries
{
    using System.Collections.Generic;

    // Everything the contact page shows that is not written in the page itself. Its words are
    // in its view; the address and the phone number beside the form are the site's constants.
    public class ContactPageViewModel
    {
        // The title and the description a search engine shows for the page.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // What stands in the fields: empty when the page opens, as typed when the form comes
        // back wrong.
        public ContactInputModel Form { get; set; }

        // The answers of "How did you hear about us?", in the order the list offers them.
        public IReadOnlyList<HeardAboutChoiceViewModel> HeardAboutChoices { get; set; }

        // The form was sent: the thanks stands where the form stood.
        public bool Sent { get; set; }

        // What stopped a form that was filled in right, said at its top, or null.
        public string Problem { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }
    }
}
