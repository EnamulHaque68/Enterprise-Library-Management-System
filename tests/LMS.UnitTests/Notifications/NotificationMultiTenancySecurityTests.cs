using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Domain.Entities.Communication;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Communication;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Notifications;

public class NotificationMultiTenancySecurityTests
{
    [Fact]
    public async Task GetNotificationsAsync_DifferentTenants_EnforcesTenantIsolation()
    {
        var tenant1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var tenant2 = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_TenantIsolation_{Guid.NewGuid()}")
            .Options;

        var userTenant1 = Guid.NewGuid();
        var userTenant2 = Guid.NewGuid();

        // Seed records for both tenants
        var tenantContext1 = new TenantContext();
        tenantContext1.SetTenant(tenant1, "TENANT1", "Tenant 1");
        using (var db1 = new LmsDbContext(options, tenantContext1))
        {
            await db1.NotificationRecords.AddAsync(
                new NotificationRecord(Guid.NewGuid(), tenant1) { UserId = userTenant1, Subject = "Tenant 1 Notice", Body = "Confidential Tenant 1 data" }
            );
            await db1.SaveChangesAsync();
        }

        var tenantContext2 = new TenantContext();
        tenantContext2.SetTenant(tenant2, "TENANT2", "Tenant 2");
        using (var db2 = new LmsDbContext(options, tenantContext2))
        {
            await db2.NotificationRecords.AddAsync(
                new NotificationRecord(Guid.NewGuid(), tenant2) { UserId = userTenant2, Subject = "Tenant 2 Notice", Body = "Confidential Tenant 2 data" }
            );
            await db2.SaveChangesAsync();
        }

        // Query as Tenant 1
        var currentUser1 = new MockCurrentUser { UserId = userTenant1, Role = "SuperAdmin" };
        var service1 = new NotificationService(
            new LmsDbContext(options, tenantContext1),
            tenantContext1,
            currentUser1,
            new EmailService(NullLogger<EmailService>.Instance),
            new NullRealtimeNotifier(),
            NullLogger<NotificationService>.Instance);

        var result1 = await service1.GetNotificationsAsync(new NotificationFilterRequest());

        result1.Items.Should().HaveCount(1);
        result1.Items.First().Subject.Should().Be("Tenant 1 Notice");
    }

    [Fact]
    public async Task GetTemplatesAsync_TenantResolution_FallsBackToGlobalWithoutLeakingOtherTenants()
    {
        var tenant1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var tenant2 = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_TemplateIsolation_{Guid.NewGuid()}")
            .Options;

        var tenantContext1 = new TenantContext();
        tenantContext1.SetTenant(tenant1, "TENANT1", "Tenant 1");

        using (var db1 = new LmsDbContext(options, tenantContext1))
        {
            await db1.NotificationTemplates.AddRangeAsync(
                new NotificationTemplate(Guid.NewGuid(), Guid.Empty, "GLOBAL_NOTICE", "Global", "Email", "Global Subject", "Global Body"),
                new NotificationTemplate(Guid.NewGuid(), tenant1, "TENANT1_CUSTOM", "T1 Custom", "Email", "T1 Subject", "T1 Body")
            );
            await db1.SaveChangesAsync();
        }

        var tenantContext2 = new TenantContext();
        tenantContext2.SetTenant(tenant2, "TENANT2", "Tenant 2");

        using (var db2 = new LmsDbContext(options, tenantContext2))
        {
            await db2.NotificationTemplates.AddAsync(
                new NotificationTemplate(Guid.NewGuid(), tenant2, "TENANT2_CUSTOM", "T2 Custom", "Email", "T2 Subject", "T2 Body")
            );
            await db2.SaveChangesAsync();
        }

        var currentUser = new MockCurrentUser { UserId = Guid.NewGuid(), Role = "Librarian" };
        var service = new NotificationService(
            new LmsDbContext(options, tenantContext1),
            tenantContext1,
            currentUser,
            new EmailService(NullLogger<EmailService>.Instance),
            new NullRealtimeNotifier(),
            NullLogger<NotificationService>.Instance);

        var templates = await service.GetTemplatesAsync();

        templates.Should().Contain(t => t.TemplateCode == "GLOBAL_NOTICE");
        templates.Should().Contain(t => t.TemplateCode == "TENANT1_CUSTOM");
        templates.Should().NotContain(t => t.TemplateCode == "TENANT2_CUSTOM"); // Tenant 2's custom template must be strictly invisible to Tenant 1
    }
}
