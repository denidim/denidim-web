namespace DenidimWeb.Services.Data.Faq
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Faq;

    using Microsoft.EntityFrameworkCore;

    // Reads visible questions from the database and fills every price mark in their answers
    // from the current service prices. Used both by /faq and by each service's own page.
    public class FaqsService : IFaqsService
    {
        private readonly IDeletableEntityRepository<Faq> faqs;
        private readonly IServicesService services;

        public FaqsService(IDeletableEntityRepository<Faq> faqs, IServicesService services)
        {
            this.faqs = faqs;
            this.services = services;
        }

        public async Task<IReadOnlyList<FaqGroupViewModel>> GetGroupsAsync()
        {
            List<Faq> read = await this.Shown()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync();

            // A question tied to a service stands under it, and its group links to the service's
            // page. So it is shown only while that service has a page. The rule is asked of the
            // rows once read: it is written for a service, and these are questions.
            List<Faq> rows = read
                .Where(x => x.ServiceId == null || ServicePageRule.Allows(x.Service))
                .ToList();

            if (rows.Count == 0)
            {
                return Array.Empty<FaqGroupViewModel>();
            }

            Dictionary<string, string> siteMarks = PriceMarks.From(await this.services.GetPricesAsync());
            var groups = new List<FaqGroupViewModel>();

            List<Faq> general = rows.Where(x => x.ServiceId == null).ToList();
            if (general.Count > 0)
            {
                groups.Add(new FaqGroupViewModel
                {
                    Heading = "General",
                    Items = general.Select(x => ItemOf(x, siteMarks)).ToList(),
                });
            }

            IEnumerable<IGrouping<int, Faq>> byService = rows
                .Where(x => x.Service != null)
                .GroupBy(x => x.Service.Id)
                .OrderBy(x => x.First().Service.DisplayOrder)
                .ThenBy(x => x.First().Service.Name);

            foreach (IGrouping<int, Faq> group in byService)
            {
                Service service = group.First().Service;
                groups.Add(new FaqGroupViewModel
                {
                    Heading = service.Name,
                    ServiceSlug = service.Slug,
                    Items = group.Select(x => ItemOf(x, siteMarks)).ToList(),
                });
            }

            return groups;
        }

        public async Task<IReadOnlyList<FaqItemViewModel>> GetForServiceAsync(string serviceSlug)
        {
            List<Faq> rows = await this.Shown()
                .Where(x => x.Service != null && x.Service.Slug == serviceSlug)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync();

            if (rows.Count == 0)
            {
                return Array.Empty<FaqItemViewModel>();
            }

            Dictionary<string, string> siteMarks = PriceMarks.From(await this.services.GetPricesAsync());

            return rows.Select(x => ItemOf(x, siteMarks)).ToList();
        }

        private static FaqItemViewModel ItemOf(Faq faq, Dictionary<string, string> siteMarks)
        {
            return new FaqItemViewModel
            {
                Question = faq.Question,
                Answer = PriceMarks.Fill(faq.Answer, MarksOf(faq, siteMarks)),
            };
        }

        // A question about the whole business names the prices any page may name. One tied to a
        // service names that service's own on top of them, as the service's page does: there
        // {price} is its price and {support} its own level of support (PriceMarks.Of).
        private static Dictionary<string, string> MarksOf(Faq faq, Dictionary<string, string> siteMarks)
        {
            if (faq.Service == null)
            {
                return siteMarks;
            }

            var marks = new Dictionary<string, string>(siteMarks);
            foreach (KeyValuePair<string, string> mark in PriceMarks.Of(faq.Service))
            {
                marks[mark.Key] = mark.Value;
            }

            return marks;
        }

        // The questions that are shown, each with its service. The service's level of support
        // and the step before it are read whether or not they are shown, a deleted one too, as
        // the service's own page reads them: a sentence that names their price cannot leave it
        // out.
        private IQueryable<Faq> Shown()
        {
            return this.faqs
                .AllAsNoTrackingWithDeleted()
                .Include(x => x.Service).ThenInclude(x => x.SupportLevel)
                .Include(x => x.Service).ThenInclude(x => x.StepBefore)
                .Where(x => x.IsVisible && !x.IsDeleted);
        }
    }
}
