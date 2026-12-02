namespace DenidimWeb.Web.ViewModels.Services
{
    // One fact in the strip under the first screen of a service's page: a small label, the fact
    // itself and one line under it, as in "Time", "3 to 4 weeks", "After we have the texts and
    // the photos."
    public class ServiceFactViewModel
    {
        public string Label { get; set; }

        public string Value { get; set; }

        public string Note { get; set; }
    }
}
