namespace DenidimWeb.Web.ViewModels.Services
{
    // One step of how a service is sold: its name and a line or two under it. The steps are
    // numbered by the stylesheet, in the order they come in.
    public class ServiceProcessStepViewModel
    {
        public string Title { get; set; }

        public string Text { get; set; }
    }
}
