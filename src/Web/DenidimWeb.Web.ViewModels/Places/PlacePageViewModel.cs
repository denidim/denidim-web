namespace DenidimWeb.Web.ViewModels.Places
{
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels.Portfolio;
    using DenidimWeb.Web.ViewModels.Reviews;
    using DenidimWeb.Web.ViewModels.Services;

    public class PlacePageViewModel
    {
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        public string Slug { get; set; }

        public string Name { get; set; }

        public string Heading { get; set; }

        public string Lede { get; set; }

        public ServiceRowViewModel StartService { get; set; }

        public string LocalHeading { get; set; }

        public IReadOnlyList<PagePointViewModel> LocalPoints { get; set; }

        public IReadOnlyList<ExampleCardViewModel> Cards { get; set; }

        public IReadOnlyList<ReviewCardViewModel> Reviews { get; set; }

        public IReadOnlyList<PageLinkViewModel> Sectors { get; set; }

        public IReadOnlyList<ServiceRowViewModel> Services { get; set; }

        public CallViewModel Call { get; set; }
    }
}
