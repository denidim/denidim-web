namespace DenidimWeb.Services.Data.Reviews
{
    using System.Collections.Generic;

    // What became of a review sent from the panel's form: saved, refused with a message for
    // each box that was wrong, or not there to save.
    public class ReviewSaveResult
    {
        private static readonly IReadOnlyDictionary<string, string> NoRefusals = new Dictionary<string, string>();

        private ReviewSaveResult(bool found, IReadOnlyDictionary<string, string> refusals)
        {
            this.Found = found;
            this.Refusals = refusals;
        }

        // False when there is no review with the number that was to be changed.
        public bool Found { get; }

        // The box each refusal is about, by its name in ReviewInputModel, and its message.
        public IReadOnlyDictionary<string, string> Refusals { get; }

        public bool Succeeded => this.Found && this.Refusals.Count == 0;

        public static ReviewSaveResult Saved()
        {
            return new ReviewSaveResult(true, NoRefusals);
        }

        public static ReviewSaveResult Refused(IReadOnlyDictionary<string, string> refusals)
        {
            return new ReviewSaveResult(true, refusals);
        }

        public static ReviewSaveResult NotFound()
        {
            return new ReviewSaveResult(false, NoRefusals);
        }
    }
}
