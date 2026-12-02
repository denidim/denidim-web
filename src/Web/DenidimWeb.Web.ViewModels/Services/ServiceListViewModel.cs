namespace DenidimWeb.Web.ViewModels.Services
{
    using System.Collections.Generic;

    // The services that are shown, in the two groups they are sold in.
    public class ServiceListViewModel
    {
        // What is built once, for a one-off price.
        public IReadOnlyList<ServiceRowViewModel> Built { get; set; }

        // What is done every month, for a price a month.
        public IReadOnlyList<ServiceRowViewModel> Monthly { get; set; }
    }
}
