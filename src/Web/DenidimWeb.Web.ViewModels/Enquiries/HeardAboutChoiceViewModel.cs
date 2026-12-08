namespace DenidimWeb.Web.ViewModels.Enquiries
{
    // One answer of the list "How did you hear about us?" on a form.
    public class HeardAboutChoiceViewModel
    {
        // What the form posts for it: the name of the answer, never its number.
        public string Word { get; set; }

        // What the visitor reads in the list.
        public string Line { get; set; }

        // The answer the form came back with, so a form sent back wrong keeps it.
        public bool Chosen { get; set; }
    }
}
