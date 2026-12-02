namespace DenidimWeb.Web.ViewModels.Services
{
    // One of the jobs a service could be, on the page of a service that is a different job for
    // every customer: whose it is, what is built for them and about what it costs.
    public class ServiceExampleViewModel
    {
        public string Name { get; set; }

        public string Text { get; set; }

        // As the text of the service words it, "£8,000 to £15,000". Null when the example
        // names no sum.
        public string Price { get; set; }
    }
}
