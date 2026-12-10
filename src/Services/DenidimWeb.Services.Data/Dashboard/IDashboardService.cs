namespace DenidimWeb.Services.Data.Dashboard
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Administration.Dashboard;

    // The dashboard's two tables of numbers. Each is for the last 30 days, or since counting
    // began when sinceCountBegan is true.
    public interface IDashboardService
    {
        // What visitors did: their visits, the forms opened and sent, the phone number and the
        // email address tapped.
        Task<VisitorCountsViewModel> GetVisitorsAsync(bool sinceCountBegan);

        // How the people who sent an enquiry heard about us, by their answer on the form.
        Task<CountTableViewModel> GetHeardAboutAsync(bool sinceCountBegan);
    }
}
