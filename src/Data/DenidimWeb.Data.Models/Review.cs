namespace DenidimWeb.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Common.Models;

    // What a customer said about the work, in their own words, with their name, their town and
    // the job that was done. The limits are the admin panel form's own (ReviewRules).
    //
    // A review holds a person's name. Like an enquiry it has no "deleted" mark, on purpose: one
    // that is deleted has to be gone, not hidden.
    public class Review : BaseModel<int>
    {
        [Required]
        [MaxLength(ReviewRules.AuthorNameMaxLength)]
        public string AuthorName { get; set; }

        [Required]
        [MaxLength(ReviewRules.TownMaxLength)]
        public string Town { get; set; }

        // The job that was done, in a few words.
        [Required]
        [MaxLength(ReviewRules.JobMaxLength)]
        public string Job { get; set; }

        [Required]
        [MaxLength(ReviewRules.TextMaxLength)]
        public string Text { get; set; }

        // The day the review was given. The newest is shown first, so a review has no order of
        // its own to keep.
        public DateOnly GivenOn { get; set; }

        public bool IsVisible { get; set; }

        // What the review is about, each only when there is one: the service that was bought,
        // the example site that came of it, and the place whose page can show it.
        public int? ServiceId { get; set; }

        public virtual Service Service { get; set; }

        public int? PortfolioProjectId { get; set; }

        public virtual PortfolioProject PortfolioProject { get; set; }

        public int? PlaceId { get; set; }

        public virtual Place Place { get; set; }
    }
}
