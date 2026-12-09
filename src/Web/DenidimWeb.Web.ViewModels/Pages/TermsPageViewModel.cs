namespace DenidimWeb.Web.ViewModels.Pages
{
    using DenidimWeb.Web.ViewModels.Services;

    public class TermsPageViewModel
    {
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        public ServicePricesViewModel Prices { get; set; }

        public CallViewModel Call { get; set; }
    }
}
