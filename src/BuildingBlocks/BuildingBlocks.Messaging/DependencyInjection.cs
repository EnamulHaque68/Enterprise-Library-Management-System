using LMS.BuildingBlocks.Messaging.Events;
using LMS.BuildingBlocks.Messaging.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace LMS.BuildingBlocks.Messaging;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksMessaging(this IServiceCollection services)
    {
        services.AddSingleton<IOutboxStore, InMemoryOutboxStore>();
        services.AddScoped<IDomainEventDispatcher, InMemoryDomainEventDispatcher>();
        return services;
    }
}
