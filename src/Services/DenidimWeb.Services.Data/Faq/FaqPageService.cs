namespace DenidimWeb.Services.Data.Faq
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Faq;

    public class FaqPageService : IFaqPageService
    {
        private readonly IFaqsService faqs;

        public FaqPageService(IFaqsService faqs)
        {
            this.faqs = faqs;
        }

        public async Task<FaqPageViewModel> GetAsync()
        {
            return new FaqPageViewModel
            {
                MetaTitle = "Questions",
                MetaDescription = "Straight answers on website prices, ownership, the free 24-hour homepage concept, hosting, timelines and how each service works at Denidim Web Services.",
                Groups = await this.faqs.GetGroupsAsync(),
                Call = new CallViewModel { Label = "Questions" },
            };
        }
    }
}
