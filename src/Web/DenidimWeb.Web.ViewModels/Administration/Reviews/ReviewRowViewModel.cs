namespace DenidimWeb.Web.ViewModels.Administration.Reviews
{
    // One review in the admin panel's list: when it was given, who gave it, for which job, and
    // whether the site shows it.
    public class ReviewRowViewModel
    {
        public int Id { get; set; }

        // "8 Dec 2026", ready to print.
        public string GivenOn { get; set; }

        // The same day for the time element's datetime attribute.
        public string GivenOnMachine { get; set; }

        public string AuthorName { get; set; }

        public string Town { get; set; }

        public string Job { get; set; }

        public bool IsVisible { get; set; }

        // Whether the site shows it, said in words, so the colour is only a help.
        public string State => this.IsVisible ? "Shown" : "Hidden";

        public string StateClass => this.IsVisible ? "is-shown" : null;
    }
}
