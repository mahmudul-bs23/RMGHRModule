using FleetHr.Api.Domain;
using FleetHr.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Services;

public sealed class OutboxProcessor
{
    private readonly FleetHrDbContext _db;
    private readonly IMailSender _mailSender;
    private readonly IDhakaClock _clock;

    public OutboxProcessor(FleetHrDbContext db, IMailSender mailSender, IDhakaClock clock)
    {
        _db = db;
        _mailSender = mailSender;
        _clock = clock;
    }

    public async Task<int> ProcessPendingBatchAsync(CancellationToken cancellationToken)
    {
        var nowUtc = _clock.UtcNow;
        var pending = await _db.LetterOutbox
            .IgnoreQueryFilters()
            .Where(o => (o.Status == OutboxStatuses.Pending || o.Status == OutboxStatuses.RetryScheduled)
                && (o.NextRetryAtUtc == null || o.NextRetryAtUtc <= nowUtc))
            .OrderBy(o => o.CreatedAtUtc)
            .Take(25)
            .ToListAsync(cancellationToken);

        foreach (var item in pending)
        {
            await ProcessSingleAsync(item, nowUtc, cancellationToken);
        }

        if (pending.Count > 0)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }

        return pending.Count;
    }

    public async Task ProcessSingleAsync(LetterOutbox item, DateTime nowUtc, CancellationToken cancellationToken)
    {
        item.AttemptCount += 1;
        try
        {
            await _mailSender.SendAsync(item.RecipientEmail, item.RenderedSubject, item.RenderedBody, cancellationToken);
            item.Status = OutboxStatuses.Sent;
            item.SentAtUtc = nowUtc;
            item.NextRetryAtUtc = null;
            item.LastError = null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            item.LastError = ex.Message;
            if (item.AttemptCount >= item.MaxAttempts)
            {
                item.Status = OutboxStatuses.Failed;
                item.NextRetryAtUtc = null;
            }
            else
            {
                item.Status = OutboxStatuses.RetryScheduled;
                var backoffMinutes = Math.Pow(2, item.AttemptCount - 1);
                item.NextRetryAtUtc = nowUtc.AddMinutes(backoffMinutes);
            }
        }
    }
}

public sealed partial class OutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxWorker> _logger;

    public OutboxWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
                await processor.ProcessPendingBatchAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogOutboxWorkerError(_logger, ex);
            }

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Error in HR letter outbox worker.")]
    private static partial void LogOutboxWorkerError(ILogger logger, Exception ex);
}
