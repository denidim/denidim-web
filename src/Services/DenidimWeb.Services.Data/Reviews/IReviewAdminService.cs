namespace DenidimWeb.Services.Data.Reviews
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    // The reviews in the admin panel. What the public pages show is IReviewsService's work: they
    // read only the reviews this one marks as shown.
    public interface IReviewAdminService
    {
        // Every review, shown and hidden, the newest first.
        Task<ReviewListViewModel> GetListAsync();

        // The form of a new review: given today, as a clock in the UK shows it, and to be shown
        // once it is saved.
        ReviewInputModel NewForm();

        // A review as its form holds it, or null when there is none with the number.
        Task<ReviewInputModel> GetForEditAsync(int id);

        // The services, the examples and the places a review can be tied to.
        Task<ReviewChoicesViewModel> GetChoicesAsync();

        // Saves a new review, or says what was wrong.
        Task<ReviewSaveResult> CreateAsync(ReviewInputModel input);

        // Saves the changes to a review, or says what was wrong, or that there is none with the
        // number.
        Task<ReviewSaveResult> UpdateAsync(int id, ReviewInputModel input);

        // Shows the review on the site, or hides it. False when there is none with the number.
        Task<bool> SetVisibleAsync(int id, bool shown);

        // One review as the list shows it, for the page that asks before it is deleted, or null
        // when there is none with the number.
        Task<ReviewRowViewModel> GetRowAsync(int id);

        // Takes the review out of the table for good. False when there is none with the number.
        Task<bool> DeleteAsync(int id);

        // How many reviews the site shows and how many are hidden, for the dashboard.
        Task<ReviewFiguresViewModel> GetFiguresAsync();
    }
}
