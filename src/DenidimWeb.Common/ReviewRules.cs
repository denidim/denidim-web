namespace DenidimWeb.Common
{
    // The limits of a review and every message of its form in the admin panel, written once.
    // The model in the database and the panel's input model take them from here, and the
    // browser gets the same ones through the data-val attributes the tag helpers write.
    public static class ReviewRules
    {
        // Longer than any real name or town.
        public const int AuthorNameMaxLength = 100;

        public const int TownMaxLength = 100;

        // The job that was done, in a few words.
        public const int JobMaxLength = 150;

        // A review is rarely more than a paragraph or two.
        public const int TextMaxLength = 2000;

        // At the top of the list, after a review was deleted there.
        public const string DeletedMessage = "The review has been deleted for good.";

        public const string AuthorNameRequiredMessage = "Please type the customer's name.";

        public const string TownRequiredMessage = "Please type the town.";

        public const string JobRequiredMessage = "Please say what the job was.";

        public const string TextRequiredMessage = "Please type the review.";

        public const string GivenOnRequiredMessage = "Please give the date of the review.";

        public const string TooLongMessage = "That is too long. Please make it shorter.";

        // Under a service, an example or a place the form sent that is not on the site: deleted
        // while the form was open, or never one of the form's choices.
        public const string ChoiceGoneMessage = "That is no longer on the site. Please choose again.";

        // At the top of the list, after a review was saved, shown or hidden: what the site shows
        // now.
        public static string SavedMessage(bool shown)
        {
            return shown
                ? "The review is saved and on the site."
                : "The review is saved. It is hidden until you show it.";
        }
    }
}
