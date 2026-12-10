namespace DenidimWeb.Web.ViewModels.Administration.Dashboard
{
    // The dashboard's table of what visitors did, with the day the count began for the note
    // under it.
    public class VisitorCountsViewModel : CountTableViewModel
    {
        // "12 November 2026": the first day anything was counted, or today before then.
        public string CountingSince { get; set; }

        // The same day for the time element's datetime attribute.
        public string CountingSinceMachine { get; set; }
    }
}
