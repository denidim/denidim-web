namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Globalization;

    using DenidimWeb.Common;

    using Xunit;

    // The moment an enquiry arrived is saved in UTC and shown in the admin panel as a clock in
    // the UK shows it. Printed as saved, it would read an hour early from late March to late
    // October, and one sent just after midnight would show the day before.
    public class UkTimeTests
    {
        [Theory]
        [InlineData("2026-07-01T12:00:00", "2026-07-01T13:00:00")] // summer: an hour ahead of UTC
        [InlineData("2026-01-15T12:00:00", "2026-01-15T12:00:00")] // winter: the same as UTC
        [InlineData("2026-10-08T23:13:00", "2026-10-09T00:13:00")] // just after midnight: not the day before
        [InlineData("2026-10-25T00:30:00", "2026-10-25T01:30:00")] // the last half hour of summer time
        [InlineData("2026-10-25T01:30:00", "2026-10-25T01:30:00")] // after the clocks go back
        public void FromUtcShouldGiveTheTimeOnAClockInTheUk(string savedAs, string shownAs)
        {
            // As it comes back from the database: a time with no zone attached.
            DateTime saved = DateTime.Parse(savedAs, CultureInfo.InvariantCulture);

            Assert.Equal(DateTime.Parse(shownAs, CultureInfo.InvariantCulture), UkTime.FromUtc(saved));
        }

        // The start of a UK day as the moment the database compares with. In summer it is an
        // hour before midnight UTC: read as UTC, an enquiry sent in that hour would be left out
        // of its day on the dashboard.
        [Theory]
        [InlineData("2026-07-01T00:00:00", "2026-06-30T23:00:00")] // summer
        [InlineData("2026-01-15T00:00:00", "2026-01-15T00:00:00")] // winter
        public void ToUtcShouldGiveTheMomentOfATimeOnAClockInTheUk(string onAUkClock, string savedAs)
        {
            DateTime moment = UkTime.ToUtc(DateTime.Parse(onAUkClock, CultureInfo.InvariantCulture));

            Assert.Equal(DateTime.Parse(savedAs, CultureInfo.InvariantCulture), moment);

            // The database driver refuses a moment that is not marked as UTC.
            Assert.Equal(DateTimeKind.Utc, moment.Kind);
        }
    }
}
