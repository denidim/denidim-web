namespace DenidimWeb.Services.Data.SiteCounts
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    // The site's count of what its visitors do: a sum for each day and each kind, and nothing
    // about any person.
    public interface ISiteCountsService
    {
        // Adds one to the day's sum of the kind. Two counts made in the same moment are both
        // kept.
        Task AddAsync(SiteCountKind kind, DateOnly day);

        // The sum of each kind from the given day on, or over every day when there is none. A
        // kind that was never counted is not in the list.
        Task<IReadOnlyDictionary<SiteCountKind, int>> GetTotalsAsync(DateOnly? since);

        // The first day anything was counted, or null before the first count.
        Task<DateOnly?> GetFirstDayAsync();
    }
}
