namespace DenidimWeb.Web
{
    using System;
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels.Administration;

    // The places of the admin panel's menu, in their order, written once. The layout asks with
    // the name of the controller that drew the page, and that controller's place is marked as
    // the one the page belongs to. A place joins the list with the part of the panel it leads
    // to, so the menu never leads to a page that is not there.
    public static class AdminMenu
    {
        public static IReadOnlyList<AdminMenuLinkViewModel> For(string controller)
        {
            return new[]
            {
                Place("Dashboard", AdminAddresses.Start, "Dashboard", controller),
                Place("Enquiries", AdminAddresses.Enquiries, "Enquiries", controller),
                Place("Reviews", AdminAddresses.Reviews, "Reviews", controller),
                Place("Account", AdminAddresses.Account, "Account", controller),
            };
        }

        private static AdminMenuLinkViewModel Place(string name, string address, string owner, string controller)
        {
            return new AdminMenuLinkViewModel
            {
                Name = name,
                Address = address,
                IsCurrent = string.Equals(owner, controller, StringComparison.OrdinalIgnoreCase),
            };
        }
    }
}
