using System.Text.Json;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Messaging.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.BackgroundJobs;

public class OutboxProcessorWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessorWorker> _logger;
    private readonly TimeSpan _pollInterval = TimeSpan.FromSeconds(5);
    private const int MaxRetries = 5;

    public OutboxProcessorWorker(IServiceProvider serviceProvider, ILogger<OutboxProcessorWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Processor Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Unexpected error occurred during Outbox processing cycle.");
            }

            try
            {
                await Task.Delay(_pollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Outbox Processor Worker stopped.");
    }

    public async Task<int> ProcessPendingMessagesAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _serviceProvider.CreateScope();
        var outboxStore = scope.ServiceProvider.GetRequiredService<IOutboxStore>();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var pending = await outboxStore.GetPendingAsync(50, cancellationToken);
        if (pending.Count == 0) return 0;

        _logger.LogDebug("Fetched {Count} pending outbox message(s) for dispatch.", pending.Count);
        int processedCount = 0;

        foreach (var message in pending)
        {
            if (message.RetryCount >= MaxRetries)
            {
                _logger.LogWarning("Outbox message {Id} exceeded max retry limit ({MaxRetries}). Marked as poison.", message.Id, MaxRetries);
                continue;
            }

            try
            {
                if (message.Type == nameof(DispatchNotificationRequest) || message.Type.EndsWith("DispatchNotificationRequest"))
                {
                    var dispatchReq = JsonSerializer.Deserialize<DispatchNotificationRequest>(message.Content);
                    if (dispatchReq != null)
                    {
                        await notificationService.DispatchTemplateNotificationAsync(dispatchReq, cancellationToken);
                    }
                }
                else if (message.Type == nameof(CreateNotificationRequest) || message.Type.EndsWith("CreateNotificationRequest"))
                {
                    var createReq = JsonSerializer.Deserialize<CreateNotificationRequest>(message.Content);
                    if (createReq != null)
                    {
                        await notificationService.CreateNotificationAsync(createReq, cancellationToken);
                    }
                }
                else
                {
                    _logger.LogInformation("Dispatched generic outbox message type {Type} with ID {Id}.", message.Type, message.Id);
                }

                await outboxStore.MarkAsProcessedAsync(message.Id, cancellationToken);
                processedCount++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process outbox message {Id} (Attempt {Attempt}).", message.Id, message.RetryCount + 1);
                await outboxStore.MarkAsFailedAsync(message.Id, ex.Message, cancellationToken);
            }
        }

        return processedCount;
    }
}
