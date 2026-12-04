using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.BackgroundJobs;

public class ScheduledTasksWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ScheduledTasksWorker> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(60);

    public ScheduledTasksWorker(IServiceProvider serviceProvider, ILogger<ScheduledTasksWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Scheduled Tasks Background Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunScheduledSweepsAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Error occurred during scheduled task sweep execution.");
            }

            try
            {
                await Task.Delay(_interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Scheduled Tasks Background Worker stopped.");
    }

    public async Task RunScheduledSweepsAsync(CancellationToken cancellationToken = default)
    {
        using var rootScope = _serviceProvider.CreateScope();
        var scopeExecutor = rootScope.ServiceProvider.GetService<ITenantScopeExecutor>();

        if (scopeExecutor != null)
        {
            var activeTenantIds = await scopeExecutor.ExecuteWithBypassAsync(async sp =>
            {
                var db = sp.GetService<LmsDbContext>();
                if (db == null) return new List<Guid>();
                return await db.Tenants
                    .AsNoTracking()
                    .Where(t => !t.IsDeleted && t.Status == "Active")
                    .Select(t => t.Id)
                    .ToListAsync(cancellationToken);
            }, cancellationToken);

            foreach (var tenantId in activeTenantIds)
            {
                await scopeExecutor.ExecuteInTenantScopeAsync(tenantId, async sp =>
                {
                    await ExecuteTenantSweepsAsync(sp, cancellationToken);
                }, cancellationToken);
            }
            return;
        }

        await ExecuteTenantSweepsAsync(rootScope.ServiceProvider, cancellationToken);
    }

    private async Task ExecuteTenantSweepsAsync(IServiceProvider scopedProvider, CancellationToken cancellationToken)
    {
        // 1. Sweep Expired Holds
        try
        {
            var reservationService = scopedProvider.GetService<IReservationService>();
            if (reservationService != null)
            {
                var holdResult = await reservationService.ProcessExpiredHoldsAsync(cancellationToken);
                if (holdResult.IsSuccess && holdResult.Value > 0)
                {
                    _logger.LogInformation("Reservation expiry sweep: Processed and expired {Count} hold(s).", holdResult.Value);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing expired holds sweep.");
        }

        // 2. Sweep Overdue Loans
        try
        {
            var circulationService = scopedProvider.GetService<ICirculationService>();
            if (circulationService != null)
            {
                var loanResult = await circulationService.ProcessOverdueLoansAsync(cancellationToken);
                if (loanResult.IsSuccess && loanResult.Value > 0)
                {
                    _logger.LogInformation("Overdue loans sweep: Detected and updated {Count} overdue loan(s).", loanResult.Value);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing overdue loans sweep.");
        }

        // 3. Due Date Reminder Dispatch Sweep
        try
        {
            var dbContext = scopedProvider.GetService<LmsDbContext>();
            var notificationService = scopedProvider.GetService<INotificationService>();
            if (dbContext != null && notificationService != null)
            {
                var upcomingDue = DateTime.UtcNow.AddDays(2);
                var loansDueSoon = await dbContext.Loans
                    .AsNoTracking()
                    .Include(l => l.Member)
                    .Include(l => l.BookCopy).ThenInclude(c => c!.Book)
                    .Where(l => l.Status == "Active" && l.DueDateUtc <= upcomingDue && l.DueDateUtc > DateTime.UtcNow)
                    .Take(25)
                    .ToListAsync(cancellationToken);

                foreach (var loan in loansDueSoon)
                {
                    var alreadySent = await dbContext.NotificationRecords
                        .AnyAsync(n => n.ReferenceId == loan.Id.ToString() && n.Type == "DueReminder", cancellationToken);

                    if (!alreadySent)
                    {
                        var memberName = loan.Member?.FullName ?? "Valued Member";
                        var bookTitle = loan.BookCopy?.Book?.Title ?? "Borrowed Book";
                        await notificationService.DispatchTemplateNotificationAsync(new DispatchNotificationRequest
                        {
                            MemberId = loan.MemberId,
                            Type = "DueReminder",
                            TemplateCode = "LOAN_DUE_REMINDER",
                            ReferenceId = loan.Id.ToString(),
                            NavigationUrl = $"/circulation/loans/{loan.Id}",
                            Variables = new Dictionary<string, string>
                            {
                                { "MemberName", memberName },
                                { "BookTitle", bookTitle },
                                { "DueDate", loan.DueDateUtc.ToString("yyyy-MM-dd") }
                            }
                        }, cancellationToken);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error dispatching due date reminders.");
        }

        // 4. Sweep Expired Exports
        try
        {
            var importExportService = scopedProvider.GetService<IImportExportService>();
            if (importExportService != null)
            {
                var cleaned = await importExportService.CleanupExpiredExportsAsync(cancellationToken);
                if (cleaned.IsSuccess && cleaned.Value > 0)
                {
                    _logger.LogInformation("Export sweep: Cleaned up {Count} expired export file(s).", cleaned.Value);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing expired exports sweep.");
        }
    }
}
