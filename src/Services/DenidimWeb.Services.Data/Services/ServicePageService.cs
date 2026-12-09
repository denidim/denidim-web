namespace DenidimWeb.Services.Data.Services
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Faq;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Pricing;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    // Puts the model of one service's page together: the texts of its row with every price
    // written over its mark, and around them what is worked out, the service's number, the
    // add-ons, its neighbours on the ladder, on the page of the monthly support the levels of
    // that support, and the example sites and the kinds of business the service leads to.
    public class ServicePageService : IServicePageService
    {
        private readonly IServicesService services;
        private readonly IPriceListService priceList;
        private readonly IPortfolioService portfolio;
        private readonly ISectorsService sectors;
        private readonly IFaqsService faqs;
        private readonly IDeletableEntityRepository<Service> rows;

        public ServicePageService(
            IServicesService services,
            IPriceListService priceList,
            IPortfolioService portfolio,
            ISectorsService sectors,
            IFaqsService faqs,
            IDeletableEntityRepository<Service> rows)
        {
            this.services = services;
            this.priceList = priceList;
            this.portfolio = portfolio;
            this.sectors = sectors;
            this.faqs = faqs;
            this.rows = rows;
        }

        public async Task<ServicePageViewModel> GetAsync(string slug)
        {
            // The step before and the level of support are read whether or not they are shown,
            // a deleted one too: a sentence that names their price cannot leave it out. The
            // add-ons are a list, so only the ones that are shown are read.
            Service service = await this.rows
                .AllAsNoTrackingWithDeleted()
                .Include(x => x.StepBefore)
                .Include(x => x.StepAfter)
                .Include(x => x.SupportLevel)
                .Include(x => x.AddOns.Where(addOn => addOn.IsVisible && !addOn.IsDeleted).OrderBy(addOn => addOn.DisplayOrder))
                .SingleOrDefaultAsync(x => x.Slug == slug && x.IsVisible && !x.IsDeleted);

            // A service with no lede has no page yet: its row is there for the lists, and the
            // texts of its page are still to be written.
            if (service == null || string.IsNullOrEmpty(service.Lede))
            {
                return null;
            }

            // The services as every list shows them. The number of this one, and the rows of
            // its neighbours on the ladder, are taken from here and not worked out a second
            // time.
            ServiceListViewModel list = await this.services.GetListAsync();
            List<ServiceRowViewModel> shown = list.Built.Concat(list.Monthly).ToList();
            ServiceRowViewModel row = shown.Single(x => x.Slug == service.Slug);

            Dictionary<string, string> prices = PricesOf(service, row);

            return new ServicePageViewModel
            {
                MetaTitle = PriceMarks.Fill(service.MetaTitle, prices),
                MetaDescription = PriceMarks.Fill(service.MetaDescription, prices),
                Heading = service.Heading,
                Service = row,
                Count = shown.Count.ToString("00", CultureInfo.InvariantCulture),
                Lede = PriceMarks.Fill(service.Lede, prices),
                Facts = FactsOf(PriceMarks.Fill(service.Facts, prices)),
                ExampleHeading = service.ExampleHeading,
                ExampleName = service.ExampleName,
                ExampleSteps = StepsOf(PriceMarks.Fill(service.ExampleSteps, prices)),
                Examples = ExamplesOf(PriceMarks.Fill(service.Examples, prices)),
                SupportLevels = await this.SupportLevelsOfAsync(service),
                Process = ProcessOf(PriceMarks.Fill(service.Process, prices)),
                Included = PointsOf(PriceMarks.Fill(service.Included, prices), shown),
                AddOns = service.AddOns.Select(AddOnOf).ToList(),
                NotIncluded = PriceMarks.Fill(service.NotIncluded, prices),

                // A step that is hidden is left off the ladder: it has no page to lead to.
                StepBefore = RowOf(shown, service.StepBefore),
                StepAfter = RowOf(shown, service.StepAfter),
                LadderNote = PriceMarks.Fill(service.LadderNote, prices),

                // The cards as every list shows them, and the kinds by the rule of when a kind
                // has a page: the other end of each link leads back here.
                Cards = await this.portfolio.GetCardsForServiceAsync(service.Slug),
                Sectors = await this.sectors.GetLinksForServiceAsync(service.Slug),
                Faqs = await this.faqs.GetForServiceAsync(service.Slug),
                Call = new CallViewModel { Label = service.Name + " " + PriceWithPeriod(row) },
            };
        }

        // The price each mark stands for on this service's page. A mark the service has no
        // price for is not in the list, and stays in the text as it is (PriceMarks).
        private static Dictionary<string, string> PricesOf(Service service, ServiceRowViewModel row)
        {
            var prices = new Dictionary<string, string>
            {
                [PriceMarks.Price] = row.Price,
            };

            if (service.SupportLevel != null)
            {
                prices[PriceMarks.Support] = PriceText.Of(service.SupportLevel.Price, service.SupportLevel.IsPriceFrom);
            }

            if (service.DescriptionPrice != null)
            {
                prices[PriceMarks.Description] = PriceText.Pounds(service.DescriptionPrice.Value);
            }

            if (service.HourPrice != null)
            {
                prices[PriceMarks.Hour] = PriceText.Pounds(service.HourPrice.Value);
            }

            if (service.StepBefore != null)
            {
                prices[PriceMarks.Before] = PriceText.Pounds(service.StepBefore.Price);

                // Moving up costs the difference: the customer has already paid for the step
                // before.
                prices[PriceMarks.MoveUp] = PriceText.Pounds(service.Price - service.StepBefore.Price);
            }

            return prices;
        }

        // "label | the fact | a line under it", a fact to a line.
        private static List<ServiceFactViewModel> FactsOf(string text)
        {
            return PageLines.Of(text)
                .Select(PageLines.Parts)
                .Select(parts => new ServiceFactViewModel
                {
                    Label = PageLines.Part(parts, 0),
                    Value = PageLines.Part(parts, 1),
                    Note = PageLines.Part(parts, 2),
                })
                .ToList();
        }

        private static List<ServiceExampleStepViewModel> StepsOf(string text)
        {
            return PageLines.Of(text)
                .Select((line, index) => new ServiceExampleStepViewModel
                {
                    Number = index + 1,
                    Text = line,
                })
                .ToList();
        }

        // "whose | what we build | about what it costs", an example to a line.
        private static List<ServiceExampleViewModel> ExamplesOf(string text)
        {
            return PageLines.Of(text)
                .Select(PageLines.Parts)
                .Select(parts => new ServiceExampleViewModel
                {
                    Name = PageLines.Part(parts, 0),
                    Text = PageLines.Part(parts, 1),
                    Price = PageLines.Part(parts, 2),
                })
                .ToList();
        }

        // "title | text", a step to a line.
        private static List<ServiceProcessStepViewModel> ProcessOf(string text)
        {
            return PageLines.Of(text)
                .Select(PageLines.Parts)
                .Select(parts => new ServiceProcessStepViewModel
                {
                    Title = PageLines.Part(parts, 0),
                    Text = PageLines.Part(parts, 1),
                })
                .ToList();
        }

        // "title | text", a point to a line. A third part is the slug of the service the point
        // leads to. A line that starts with a label in square brackets is a part of the point
        // above it, shown in a box of its own under that point.
        private static List<ServicePointViewModel> PointsOf(string text, List<ServiceRowViewModel> shown)
        {
            var points = new List<ServicePointViewModel>();
            List<ServiceChoiceViewModel> choices = null;

            foreach (string line in PageLines.Of(text))
            {
                int labelEnd = line.IndexOf(']');

                if (line[0] == '[' && labelEnd > 0 && choices != null)
                {
                    string[] choice = PageLines.Parts(line.Substring(labelEnd + 1));

                    choices.Add(new ServiceChoiceViewModel
                    {
                        Label = line.Substring(1, labelEnd - 1).Trim(),
                        Title = PageLines.Part(choice, 0),
                        Text = PageLines.Part(choice, 1),
                    });

                    continue;
                }

                string[] parts = PageLines.Parts(line);
                string leadsToSlug = PageLines.Part(parts, 2);

                // A point leads only to a service that is shown: any other has no page.
                ServiceRowViewModel leadsTo = shown.FirstOrDefault(x => x.Slug == leadsToSlug);

                choices = new List<ServiceChoiceViewModel>();
                points.Add(new ServicePointViewModel
                {
                    Title = PageLines.Part(parts, 0),
                    Text = PageLines.Part(parts, 1),
                    LinkSlug = leadsTo?.Slug,
                    LinkNumber = leadsTo?.Number,
                    Choices = choices,
                });
            }

            return points;
        }

        private static AddOnViewModel AddOnOf(AddOn addOn)
        {
            return new AddOnViewModel
            {
                Name = addOn.Name,
                Price = PriceText.Of(addOn.Price, addOn.IsPriceFrom, addOn.PriceNote),
            };
        }

        private static ServiceRowViewModel RowOf(List<ServiceRowViewModel> shown, Service step)
        {
            return step == null ? null : shown.FirstOrDefault(x => x.Slug == step.Slug);
        }

        // "from £35 a month" for a service done every month, the price alone for one that is
        // built.
        private static string PriceWithPeriod(ServiceRowViewModel row)
        {
            return row.PricePeriod == null ? row.Price : row.Price + " " + row.PricePeriod;
        }

        // The levels of the monthly support are rows of their own, with their own prices, and
        // the page of that one service lists them. No other service's page does: it names the
        // price of its own level in a sentence.
        private async Task<IReadOnlyList<SupportLevelViewModel>> SupportLevelsOfAsync(Service service)
        {
            if (service.Slug != ServiceSlugs.Support)
            {
                return new List<SupportLevelViewModel>();
            }

            return await this.priceList.GetSupportLevelsAsync();
        }
    }
}
