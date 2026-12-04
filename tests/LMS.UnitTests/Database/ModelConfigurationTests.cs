using FluentAssertions;
using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Domain.Entities.Circulation;
using LMS.BuildingBlocks.Domain.Entities.Finance;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Reservations;
using LMS.BuildingBlocks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LMS.UnitTests.Database;

public class ModelConfigurationTests
{
    private static LmsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LmsDbContext(options);
    }

    [Fact]
    public void Model_ShouldContainAll16FunctionalSchemas()
    {
        using var context = CreateContext();
        var model = context.Model;

        var expectedSchemas = new[]
        {
            "platform",
            "identity",
            "library",
            "catalog",
            "inventory",
            "members",
            "membership",
            "circulation",
            "reservations",
            "finance",
            "procurement",
            "communication",
            "digital",
            "events",
            "audit",
            "settings"
        };

        var actualSchemas = model.GetEntityTypes()
            .Select(e => e.GetSchema())
            .Where(s => !string.IsNullOrEmpty(s))
            .Distinct()
            .ToList();

        foreach (var schema in expectedSchemas)
        {
            actualSchemas.Should().Contain(schema, $"Schema '{schema}' must be configured in LmsDbContext");
        }
    }

    [Fact]
    public void AllEntities_ShouldHaveDefinedPrimaryKey()
    {
        using var context = CreateContext();
        var entityTypes = context.Model.GetEntityTypes();

        foreach (var entity in entityTypes)
        {
            var primaryKey = entity.FindPrimaryKey();
            primaryKey.Should().NotBeNull($"Entity '{entity.ClrType.Name}' must have a primary key defined.");
        }
    }

    [Fact]
    public void ConcurrencyTokens_ShouldBeConfigured_OnOptimisticConcurrencyEntities()
    {
        using var context = CreateContext();
        var model = context.Model;

        var bookCopyType = model.FindEntityType(typeof(BookCopy))!;
        var bookCopyRowVersion = bookCopyType.FindProperty(nameof(BookCopy.RowVersion));
        bookCopyRowVersion.Should().NotBeNull();
        bookCopyRowVersion!.IsConcurrencyToken.Should().BeTrue();

        var loanType = model.FindEntityType(typeof(Loan))!;
        var loanRowVersion = loanType.FindProperty(nameof(Loan.RowVersion));
        loanRowVersion.Should().NotBeNull();
        loanRowVersion!.IsConcurrencyToken.Should().BeTrue();

        var reservationType = model.FindEntityType(typeof(Reservation))!;
        var reservationRowVersion = reservationType.FindProperty(nameof(Reservation.RowVersion));
        reservationRowVersion.Should().NotBeNull();
        reservationRowVersion!.IsConcurrencyToken.Should().BeTrue();
    }

    [Fact]
    public void MonetaryProperties_ShouldHaveStandardPrecision18Scale2()
    {
        using var context = CreateContext();
        var model = context.Model;

        var fineChargeType = model.FindEntityType(typeof(FineCharge))!;
        var amountProp = fineChargeType.FindProperty(nameof(FineCharge.Amount))!;
        amountProp.GetPrecision().Should().Be(18);
        amountProp.GetScale().Should().Be(2);

        var paymentType = model.FindEntityType(typeof(Payment))!;
        var paymentAmountProp = paymentType.FindProperty(nameof(Payment.Amount))!;
        paymentAmountProp.GetPrecision().Should().Be(18);
        paymentAmountProp.GetScale().Should().Be(2);

        var bookCopyType = model.FindEntityType(typeof(BookCopy))!;
        var priceProp = bookCopyType.FindProperty(nameof(BookCopy.Price))!;
        priceProp.GetPrecision().Should().Be(18);
        priceProp.GetScale().Should().Be(2);
    }

    [Fact]
    public void TenantEntities_ShouldImplementBaseTenantEntity()
    {
        using var context = CreateContext();
        var model = context.Model;

        var tenantOwnedTypes = model.GetEntityTypes()
            .Where(e => typeof(BaseTenantEntity).IsAssignableFrom(e.ClrType))
            .ToList();

        tenantOwnedTypes.Should().NotBeEmpty();
        foreach (var entity in tenantOwnedTypes)
        {
            var tenantIdProp = entity.FindProperty(nameof(BaseTenantEntity.TenantId));
            tenantIdProp.Should().NotBeNull($"Tenant-owned entity '{entity.ClrType.Name}' must have a TenantId property.");
        }
    }
}
