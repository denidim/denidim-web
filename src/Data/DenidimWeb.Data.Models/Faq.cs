namespace DenidimWeb.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Data.Common.Models;

    // A question customers ask, with its answer.
    public class Faq : BaseDeletableModel<int>
    {
        // The fixed key for a question added by the seeder (FaqCodes). The admin panel
        // neither shows it nor changes it, and a question added there has none.
        [MaxLength(60)]
        public string Code { get; set; }

        [Required]
        [MaxLength(300)]
        public string Question { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Answer { get; set; }

        // Lower comes first.
        public int DisplayOrder { get; set; }

        public bool IsVisible { get; set; }

        // The service the question is about, when it is about one. It is then shown on that
        // service's page as well as on the page of all questions. A question about no one
        // service is shown only on the page of all questions.
        public int? ServiceId { get; set; }

        public virtual Service Service { get; set; }
    }
}
