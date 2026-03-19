using DMT.Web.Application.Telemetry.Events;
using DMT.Web.Application.Telemetry.Results;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Application.Telemetry.Services;

public sealed class TelemetryReader(IDbContextFactory<AppDbContext> dbContextFactory)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;

    public async Task<ClickMetricsResult> GetClickMetricsAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default)
    {
        var period = CalculateComparisonPeriod(start, end);
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var currentClicks = await db.Clicks
            .Where(c => c.Timestamp >= period.CurrentStart && c.Timestamp < period.CurrentEnd)
            .OrderByDescending(c => c.Timestamp)
            .ProjectToType<ClickEvent>()
            .ToListAsync(cancellationToken);

        int previousClicksCount = await db.Clicks
            .Where(c => c.Timestamp >= period.PreviousStart && c.Timestamp < period.PreviousEnd)
            .CountAsync(cancellationToken);

        return new ClickMetricsResult
        {
            Clicks = currentClicks,
            Range = period.Range,
            PreviousClickCount = previousClicksCount
        };
    }

    private sealed record ComparisonPeriod(DateTime CurrentStart, DateTime CurrentEnd, DateTime PreviousStart, DateTime PreviousEnd, double Range);

    private static ComparisonPeriod CalculateComparisonPeriod(DateTime start, DateTime end)
    {
        var currentStart = start;
        var currentEnd = end.AddDays(1);
        double range = Math.Round((currentEnd - currentStart).TotalDays);
        var previousStart = currentStart.AddDays(-range);
        var previousEnd = currentStart;

        return new ComparisonPeriod(currentStart, currentEnd, previousStart, previousEnd, range);
    }
}
