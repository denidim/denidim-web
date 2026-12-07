namespace DenidimWeb.Data.Models
{
    // An add-on an example site shows on top of its service, and how many times: a site with
    // more pages than its service holds shows "An extra page" once for each page more. What a
    // site like it costs is the service's price and each add-on's price times its count.
    //
    // One row for each pair of an example and an add-on. The pair is the key, so an add-on is
    // counted once per example and not listed twice.
    public class PortfolioProjectAddOn
    {
        // The fewest times an add-on can be shown. A pair with none is no pair: the row is
        // removed instead. The database holds the same rule.
        public const int MinCount = 1;

        public int ProjectId { get; set; }

        public virtual PortfolioProject Project { get; set; }

        public int AddOnId { get; set; }

        public virtual AddOn AddOn { get; set; }

        public int Count { get; set; }
    }
}
