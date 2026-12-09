namespace DenidimWeb.Web.ViewModels.Services
{
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels.Faq;
    using DenidimWeb.Web.ViewModels.Portfolio;

    // Everything the page of one service shows. The texts come from the service's row, with
    // each price written over its mark. The number, the prices and the ladder are worked out.
    //
    // A block the service has no text for is an empty list or null, and the page leaves it off.
    public class ServicePageViewModel
    {
        // The title and the description a search engine shows for the page.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // The one main heading.
        public string Heading { get; set; }

        // The service as any list shows it: its number, its name, the line under the name and
        // its price.
        public ServiceRowViewModel Service { get; set; }

        // How many services are shown, written as the numbers are: "08".
        public string Count { get; set; }

        // The lines under the main heading.
        public string Lede { get; set; }

        // The facts in the strip under the first screen.
        public IReadOnlyList<ServiceFactViewModel> Facts { get; set; }

        // The heading above the example, whose day the example follows, and its steps.
        public string ExampleHeading { get; set; }

        public string ExampleName { get; set; }

        public IReadOnlyList<ServiceExampleStepViewModel> ExampleSteps { get; set; }

        // A few jobs the service could be, for a service that is a different job every time.
        public IReadOnlyList<ServiceExampleViewModel> Examples { get; set; }

        // The levels of the monthly support, on the page of that service. Empty on every
        // other page.
        public IReadOnlyList<SupportLevelViewModel> SupportLevels { get; set; }

        // How the service is sold, a step at a time, when that takes more than a price and a
        // start.
        public IReadOnlyList<ServiceProcessStepViewModel> Process { get; set; }

        // "What is in it".
        public IReadOnlyList<ServicePointViewModel> Included { get; set; }

        // What can be added for a price of its own, and what else is not in the price.
        public IReadOnlyList<AddOnViewModel> AddOns { get; set; }

        public string NotIncluded { get; set; }

        // The ladder: the service before this one and the service after it, each as a row, or
        // null where there is none or it is not shown. Then the line under the ladder.
        public ServiceRowViewModel StepBefore { get; set; }

        public ServiceRowViewModel StepAfter { get; set; }

        public string LadderNote { get; set; }

        // The example sites that show this service, as cards, and the kinds of business it
        // suits that have a page, each a link to it. A service no example shows still leads to
        // its kinds.
        public IReadOnlyList<ExampleCardViewModel> Cards { get; set; }

        public IReadOnlyList<PageLinkViewModel> Sectors { get; set; }

        // Questions customers ask about this service.
        public IReadOnlyList<FaqItemViewModel> Faqs { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }

        // The box beside "What is in it" has something to say.
        public bool HasNotIncluded => this.AddOns.Count > 0 || !string.IsNullOrEmpty(this.NotIncluded);

        // The service stands on a ladder: there is a step to show beside it.
        public bool HasLadder => this.StepBefore != null || this.StepAfter != null;

        // There is an example or a kind of business to lead to.
        public bool HasWork => this.Cards.Count > 0 || this.Sectors.Count > 0;
    }
}
