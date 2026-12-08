namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Enquiries;
    using DenidimWeb.Web.ViewModels.Services;

    // Puts the model of the page of the free homepage concept together. The page is not kept in
    // the database, so its title and its description are written here. It says what a finished
    // website costs, above the form and in its description, so that the price comes from the
    // services.
    public class ConceptPageService : IConceptPageService
    {
        private readonly IServicesService services;

        public ConceptPageService(IServicesService services)
        {
            this.services = services;
        }

        public async Task<ConceptPageViewModel> GetAsync(ConceptInputModel form, bool sent, string problem)
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();
            form ??= new ConceptInputModel();

            return new ConceptPageViewModel
            {
                MetaTitle = "Free Website Mockup in 24 Hours, Before You Pay",
                MetaDescription = "Answer three short questions and get a free mockup of your homepage within 24 hours, before you pay. No obligation. A finished website is from " + prices.Website + ", paid once.",
                WebsitePrice = prices.Website,
                Form = form,
                HeardAboutChoices = HeardAboutAnswers.ChoicesFor(form.HeardAbout),
                Sent = sent,
                Problem = problem,
            };
        }
    }
}
