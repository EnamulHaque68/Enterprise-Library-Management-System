using FluentAssertions;
using LMS.BuildingBlocks.Domain.Aggregates;
using LMS.BuildingBlocks.Domain.Events;
using Xunit;

namespace LMS.UnitTests.Domain;

public sealed record SampleDomainEvent(Guid EventId, DateTime OccurredOnUtc, string Payload) : IDomainEvent;

public class SampleAggregate : AggregateRoot
{
    public void DoSomething(string text)
    {
        AddDomainEvent(new SampleDomainEvent(Guid.NewGuid(), DateTime.UtcNow, text));
    }
}

public class AggregateRootTests
{
    [Fact]
    public void AddDomainEvent_ShouldAppendEventToDomainEvents()
    {
        var aggregate = new SampleAggregate();
        aggregate.DoSomething("Test Action");

        aggregate.DomainEvents.Should().HaveCount(1);
        aggregate.DomainEvents.First().Should().BeOfType<SampleDomainEvent>();
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var aggregate = new SampleAggregate();
        aggregate.DoSomething("Action 1");
        aggregate.DoSomething("Action 2");

        aggregate.DomainEvents.Should().HaveCount(2);

        aggregate.ClearDomainEvents();

        aggregate.DomainEvents.Should().BeEmpty();
    }
}
