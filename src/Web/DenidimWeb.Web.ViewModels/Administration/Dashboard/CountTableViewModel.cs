namespace DenidimWeb.Web.ViewModels.Administration.Dashboard
{
    using System.Collections.Generic;

    // One of the dashboard's tables of numbers, for one of its two periods: the last 30 days, or
    // since counting began.
    public class CountTableViewModel
    {
        public bool IsSinceCountBegan { get; set; }

        public IReadOnlyList<CountRowViewModel> Rows { get; set; }
    }
}
