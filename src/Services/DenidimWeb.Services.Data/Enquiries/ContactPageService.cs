namespace DenidimWeb.Services.Data.Enquiries
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Enquiries;
    using DenidimWeb.Web.ViewModels.Services;

    // Puts the model of the contact page together. The page is not kept in the database, so its
    // title and its description are written here; the call at its end names the price of a
    // website, which comes from the services.
    public class ContactPageService : IContactPageService
    {
        private readonly IServicesService services;

        public ContactPageService(IServicesService services)
        {
            this.services = services;
        }

        public async Task<ContactPageViewModel> GetAsync(ContactInputModel form, bool sent, string problem)
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();
            form ??= new ContactInputModel();

            return new ContactPageViewModel
            {
                MetaTitle = "Contact",
                MetaDescription = "Ask about a website, a price or how it all works. Reach " + GlobalConstants.SystemName + " by form, by email or by phone, and get a reply within one working day.",
                Form = form,
                HeardAboutChoices = HeardAboutAnswers.ChoicesFor(form.HeardAbout),
                Sent = sent,
                Problem = problem,
                Call = new CallViewModel { Label = "Websites from " + prices.Website },
            };
        }
    }
}
