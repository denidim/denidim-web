namespace DenidimWeb.Web
{
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels;

    // The breadcrumbs of each kind of page: the trail from the home page down to the page
    // itself (_Breadcrumbs.cshtml). Every page below the home page carries one. For a visitor it
    // is the way back up, and for a search engine it says what the page is a part of.
    //
    // The trails are written here and not in the views, so two pages of one kind cannot name
    // the steps above them in two ways.
    public static class SiteBreadcrumbs
    {
        // Home, then the list of prices.
        public static IReadOnlyList<BreadcrumbViewModel> ForPricing()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Pricing" },
            };
        }

        // Home, then the about page.
        public static IReadOnlyList<BreadcrumbViewModel> ForAbout()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "About" },
            };
        }

        // Home, then the terms page.
        public static IReadOnlyList<BreadcrumbViewModel> ForTerms()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Terms" },
            };
        }

        // Home, then the privacy page.
        public static IReadOnlyList<BreadcrumbViewModel> ForPrivacy()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Privacy" },
            };
        }

        // Home, then the cookies page.
        public static IReadOnlyList<BreadcrumbViewModel> ForCookies()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Cookies" },
            };
        }

        // Home, then the page of every step of a job. The trail says "How it goes", as the
        // footer's link and the home page's part do.
        public static IReadOnlyList<BreadcrumbViewModel> ForHowItWorks()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "How it goes" },
            };
        }

        // Home, then the questions page.
        public static IReadOnlyList<BreadcrumbViewModel> ForFaq()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Questions" },
            };
        }

        // Home, then the reviews page.
        public static IReadOnlyList<BreadcrumbViewModel> ForReviews()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Reviews" },
            };
        }

        // Home, then a place's page ("Web design in Surrey").
        public static IReadOnlyList<BreadcrumbViewModel> ForPlace(string name)
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Web design in " + name },
            };
        }

        // Home, then the contact page.
        public static IReadOnlyList<BreadcrumbViewModel> ForContact()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Contact" },
            };
        }

        // Home, then the page of the free homepage concept. The trail says "concept", as every
        // button that leads to the page does.
        public static IReadOnlyList<BreadcrumbViewModel> ForConcept()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Free homepage concept" },
            };
        }

        // Home, then the list of services.
        public static IReadOnlyList<BreadcrumbViewModel> ForServices()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Services" },
            };
        }

        // Home, then the list of the example sites.
        public static IReadOnlyList<BreadcrumbViewModel> ForWork()
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Example sites" },
            };
        }

        // Home, the list of the example sites, then the example itself.
        public static IReadOnlyList<BreadcrumbViewModel> ForExample(string name)
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Example sites", Address = SiteAddresses.Work },
                new BreadcrumbViewModel { Name = name },
            };
        }

        // Home, then the page of the kind of business, read as one phrase: "Websites for
        // garages". There is no step between: no page lists the kinds.
        public static IReadOnlyList<BreadcrumbViewModel> ForSector(string name)
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Websites for " + char.ToLowerInvariant(name[0]) + name.Substring(1) },
            };
        }

        // Home, the list of services, then the service itself.
        public static IReadOnlyList<BreadcrumbViewModel> ForService(string name)
        {
            return new[]
            {
                new BreadcrumbViewModel { Name = "Home", Address = SiteAddresses.Home },
                new BreadcrumbViewModel { Name = "Services", Address = SiteAddresses.Services },
                new BreadcrumbViewModel { Name = name },
            };
        }
    }
}
