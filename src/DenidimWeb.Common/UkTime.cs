namespace DenidimWeb.Common
{
    using System;

    // The business's own clock. Every moment the site saves is in UTC (an enquiry's arrival
    // among them), and printed as saved it reads an hour early all summer, and an enquiry sent
    // just after midnight shows the day before. A page that shows such a moment to a person
    // converts it here. The server's own clock is no help: it is UTC on a server and UK time
    // only on a developer's machine.
    public static class UkTime
    {
        private static readonly TimeZoneInfo Zone = FindZone();

        // A moment the site saved, as a clock in the UK shows it.
        public static DateTime FromUtc(DateTime utc)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);
        }

        // The other way: a time on a UK clock as the moment to compare saved ones with, such as
        // the start of the day the count of visits began.
        public static DateTime ToUtc(DateTime uk)
        {
            return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(uk, DateTimeKind.Unspecified), Zone);
        }

        // The zone goes by one name on Linux and another on Windows. A machine that knows
        // neither shows the time as it was saved, rather than an error page.
        private static TimeZoneInfo FindZone()
        {
            foreach (var id in new[] { "Europe/London", "GMT Standard Time" })
            {
                if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo zone))
                {
                    return zone;
                }
            }

            return TimeZoneInfo.Utc;
        }
    }
}
