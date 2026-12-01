namespace DenidimWeb.Web
{
    using Microsoft.Extensions.Hosting;

    // What tells a copy of the site from the live one at a glance: a strip across the top of every
    // page and a mark in front of the tab's title. A preview looks exactly like the live site, so
    // without the two a test enquiry meant for one is easily sent on the other. The live site,
    // Production, shows neither.
    public static class EnvironmentMark
    {
        public static string Strip(IHostEnvironment environment)
        {
            return environment.IsProduction()
                ? null
                : $"TEST SITE ({environment.EnvironmentName.ToLowerInvariant()}). Enquiries and emails here are not real.";
        }

        public static string TitlePrefix(IHostEnvironment environment)
        {
            return environment.IsProduction()
                ? string.Empty
                : $"[{environment.EnvironmentName.ToUpperInvariant()}] ";
        }
    }
}
