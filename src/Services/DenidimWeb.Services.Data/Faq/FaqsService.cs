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
            List<Faq> rows = await this.faqs
                .AllAsNoTracking()
                .Include(x => x.Service)
                .Where(x => x.IsVisible && (x.ServiceId == null || (x.Service.IsVisible && !x.Service.IsDeleted)))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync();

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
            List<Faq> rows = await this.faqs
                .AllAsNoTracking()
                .Include(x => x.Service)
                .Where(x => x.IsVisible && x.Service != null && x.Service.Slug == serviceSlug)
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
                Answer = PriceMarks.Fill(faq.Answer, BuildMarks(siteMarks, faq.Service)),
            };
        }

        private static Dictionary<string, string> BuildMarks(Dictionary<string, string> siteMarks, Service service)
        {
            var marks = new Dictionary<string, string>(siteMarks);
            if (service == null)
            {
                return marks;
            }

            marks[PriceMarks.Price] = PriceText.Of(service.Price, service.IsPriceFrom);

            if (service.DescriptionPrice != null)
            {
                marks[PriceMarks.Description] = PriceText.Pounds(service.DescriptionPrice.Value);
            }

            if (service.HourPrice != null)
            {
                marks[PriceMarks.Hour] = PriceText.Pounds(service.HourPrice.Value);
            }

            return marks;
        }
    }
}
