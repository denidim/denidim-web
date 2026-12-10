namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.SiteCounts;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Diagnostics;

    using Xunit;

    // The site's count of what its visitors do, a sum for each day and each kind. On a real
    // database: one is added by a statement the database itself runs ("Count = Count + 1"), and
    // "one row for a day and a kind" is a rule only a real database keeps.
    public sealed class SiteCountsTests : IDisposable
    {
        private static readonly DateOnly Monday = new DateOnly(2026, 11, 16);

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task TheFirstOfADayMakesItsRowAndTheNextAreAddedToIt()
        {
            using (ApplicationDbContext context = this.database.NewContext())
            {
                SiteCountsService service = Service(context);
                await service.AddAsync(SiteCountKind.CallTapped, Monday);
                await service.AddAsync(SiteCountKind.CallTapped, Monday);
                await service.AddAsync(SiteCountKind.CallTapped, Monday);
            }

            using ApplicationDbContext reader = this.database.NewContext();
            SiteCount row = await reader.SiteCounts.SingleAsync();
            Assert.Equal(Monday, row.Day);
            Assert.Equal(SiteCountKind.CallTapped, row.Kind);
            Assert.Equal(3, row.Count);
        }

        [Fact]
        public async Task EachKindAndEachDayHasItsOwnSumAndTheTotalsAddTheDaysUp()
        {
            DateOnly tuesday = Monday.AddDays(1);
            using ApplicationDbContext context = this.database.NewContext();
            SiteCountsService service = Service(context);
            await service.AddAsync(SiteCountKind.VisitOnPhone, Monday);
            await service.AddAsync(SiteCountKind.VisitOnPhone, Monday);
            await service.AddAsync(SiteCountKind.VisitOnComputer, Monday);
            await service.AddAsync(SiteCountKind.VisitOnPhone, tuesday);

            using (ApplicationDbContext reader = this.database.NewContext())
            {
                Assert.Equal(3, await reader.SiteCounts.CountAsync());
            }

            IReadOnlyDictionary<SiteCountKind, int> everyDay = await service.GetTotalsAsync(null);
            Assert.Equal(3, everyDay[SiteCountKind.VisitOnPhone]);
            Assert.Equal(1, everyDay[SiteCountKind.VisitOnComputer]);

            // A kind that was never counted is not there, and the dashboard shows it as nought.
            Assert.False(everyDay.ContainsKey(SiteCountKind.EmailTapped));

            IReadOnlyDictionary<SiteCountKind, int> fromTuesday = await service.GetTotalsAsync(tuesday);
            Assert.Equal(1, fromTuesday[SiteCountKind.VisitOnPhone]);
            Assert.False(fromTuesday.ContainsKey(SiteCountKind.VisitOnComputer));
        }

        [Fact]
        public async Task TheFirstDayIsTheEarliestOneCountedAndThereIsNoneBeforeAnyCount()
        {
            using ApplicationDbContext context = this.database.NewContext();
            SiteCountsService service = Service(context);
            Assert.Null(await service.GetFirstDayAsync());

            await service.AddAsync(SiteCountKind.ConceptOpened, Monday.AddDays(2));
            await service.AddAsync(SiteCountKind.EmailTapped, Monday);

            Assert.Equal(Monday, await service.GetFirstDayAsync());
        }

        // Two visitors counted in the same moment, the day's first of their kind: both find no
        // row, and both make one. The key refuses the second row. Without the second try its
        // count would be lost, and the visitor would get an error for a count.
        [Fact]
        public async Task TwoCountsMadeAtOnceAreBothKept()
        {
            var otherVisitor = new AnotherCountFirst(this.database, SiteCountKind.ContactOpened, Monday);
            using (ApplicationDbContext context = this.database.NewContext(otherVisitor))
            {
                await Service(context).AddAsync(SiteCountKind.ContactOpened, Monday);
            }

            Assert.True(otherVisitor.HasCounted, "The other visitor's count was never made.");
            using ApplicationDbContext reader = this.database.NewContext();
            SiteCount row = await reader.SiteCounts.SingleAsync();
            Assert.Equal(2, row.Count);
        }

        // The database refuses a kind the site does not know and a sum below zero
        // (SiteCountConfiguration).
        [Theory]
        [InlineData(6, 1)]
        [InlineData(-1, 1)]
        [InlineData((int)SiteCountKind.CallTapped, -1)]
        public async Task TheDatabaseRefusesAnUnknownKindAndASumBelowZero(int kind, int count)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.SiteCounts.Add(new SiteCount { Day = Monday, Kind = (SiteCountKind)kind, Count = count });

            await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        }

        private static SiteCountsService Service(ApplicationDbContext context)
        {
            return new SiteCountsService(new EfRepository<SiteCount>(context));
        }

        // Makes the row of another visitor's count, through a context of its own, just before
        // the first save of the context it is attached to: after that context found no row, and
        // before it makes one.
        private sealed class AnotherCountFirst : SaveChangesInterceptor
        {
            private readonly TestDatabase database;
            private readonly SiteCountKind kind;
            private readonly DateOnly day;

            public AnotherCountFirst(TestDatabase database, SiteCountKind kind, DateOnly day)
            {
                this.database = database;
                this.kind = kind;
                this.day = day;
            }

            public bool HasCounted { get; private set; }

            public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
                DbContextEventData eventData,
                InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
            {
                if (!this.HasCounted)
                {
                    this.HasCounted = true;
                    using ApplicationDbContext other = this.database.NewContext();
                    other.SiteCounts.Add(new SiteCount { Day = this.day, Kind = this.kind, Count = 1 });
                    await other.SaveChangesAsync(cancellationToken);
                }

                return result;
            }
        }
    }
}
