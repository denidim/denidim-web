namespace DenidimWeb.Web.Tests
{
    using System.Linq;

    using DenidimWeb.Web.ViewModels.Administration;

    using Xunit;

    public class AdminMenuTests
    {
        // The menu marks the place the page on the screen belongs to, and no other, so the
        // administrator sees where they are.
        [Fact]
        public void ThePlaceOfThePageIsMarkedAndNoOther()
        {
            AdminMenuLinkViewModel dashboard = AdminMenu.For("Dashboard").Single(place => place.IsCurrent);

            Assert.Equal(AdminAddresses.Start, dashboard.Address);
            Assert.DoesNotContain(AdminMenu.For("Elsewhere"), place => place.IsCurrent);
        }
    }
}
