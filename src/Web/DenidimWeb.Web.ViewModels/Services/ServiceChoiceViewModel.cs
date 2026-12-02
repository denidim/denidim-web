namespace DenidimWeb.Web.ViewModels.Services
{
    // One of the parts of a point of "What is in it", shown in a box of its own under the
    // point: a small label, a title and a line or two. The parts are what the customer chooses
    // between ("Either", "Or"), or what is done when ("Month 1", "Every month").
    public class ServiceChoiceViewModel
    {
        public string Label { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }
    }
}
