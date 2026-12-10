namespace DenidimWeb.Services.Data.SiteCounts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    public class SiteCountsService : ISiteCountsService
    {
        private readonly IRepository<SiteCount> siteCounts;

        public SiteCountsService(IRepository<SiteCount> siteCounts)
        {
            this.siteCounts = siteCounts;
        }

        public async Task AddAsync(SiteCountKind kind, DateOnly day)
        {
            if (await this.AddOneAsync(kind, day))
            {
                return;
            }

            // The day's first of its kind: the row is made, already counting one.
            var first = new SiteCount { Day = day, Kind = kind, Count = 1 };
            try
            {
                await this.siteCounts.AddAsync(first);
                await this.siteCounts.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Another visitor's count made the row in the same moment, and the key (the day
                // and the kind) refused a second one. The row is there now, so this one is added
                // to it. The refused row is let go first: deleting a row that was never saved
                // only stops the context from trying to save it again.
                this.siteCounts.Delete(first);
                await this.AddOneAsync(kind, day);
            }
        }

        public async Task<IReadOnlyDictionary<SiteCountKind, int>> GetTotalsAsync(DateOnly? since)
        {
            IQueryable<SiteCount> counts = this.siteCounts.AllAsNoTracking();
            if (since.HasValue)
            {
                counts = counts.Where(count => count.Day >= since.Value);
            }

            return await counts
                .GroupBy(count => count.Kind)
                .Select(group => new { Kind = group.Key, Count = group.Sum(count => count.Count) })
                .ToDictionaryAsync(total => total.Kind, total => total.Count);
        }

        public async Task<DateOnly?> GetFirstDayAsync()
        {
            return await this.siteCounts.AllAsNoTracking()
                .OrderBy(count => count.Day)
                .Select(count => (DateOnly?)count.Day)
                .FirstOrDefaultAsync();
        }

        // The adding is one statement the database runs by itself ("Count = Count + 1"), not a
        // read followed by a write: two visitors counted in the same moment would both read 5
        // and both write 6. False when the day has no row of this kind yet.
        private async Task<bool> AddOneAsync(SiteCountKind kind, DateOnly day)
        {
            int changed = await this.siteCounts.All()
                .Where(count => count.Day == day && count.Kind == kind)
                .ExecuteUpdateAsync(row => row.SetProperty(count => count.Count, count => count.Count + 1));

            return changed > 0;
        }
    }
}
