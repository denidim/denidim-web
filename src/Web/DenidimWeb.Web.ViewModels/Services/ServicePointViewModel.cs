namespace DenidimWeb.Web.ViewModels.Services
{
    using System.Collections.Generic;

    // One point of "What is in it" on a service's page: a title and a line or two under it.
    public class ServicePointViewModel
    {
        public string Title { get; set; }

        public string Text { get; set; }

        // The service the point leads to, when it stands for a whole other service ("Everything
        // in a website"): the slug of its page and its number. Null when the point leads
        // nowhere, or when that service is not shown.
        public string LinkSlug { get; set; }

        public string LinkNumber { get; set; }

        // What the customer chooses between, when the point is one of a few. Empty for a plain
        // point.
        public IReadOnlyList<ServiceChoiceViewModel> Choices { get; set; }
    }
}
