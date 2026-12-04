using LMS.BuildingBlocks.Domain.Entities.Audit;
using LMS.BuildingBlocks.Domain.Entities.Catalog;
using LMS.BuildingBlocks.Domain.Entities.Communication;
using LMS.BuildingBlocks.Domain.Entities.Digital;
using LMS.BuildingBlocks.Domain.Entities.Events;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Domain.Entities.Inventory;
using LMS.BuildingBlocks.Domain.Entities.Library;
using LMS.BuildingBlocks.Domain.Entities.Members;
using LMS.BuildingBlocks.Domain.Entities.Membership;
using LMS.BuildingBlocks.Domain.Entities.Platform;
using LMS.BuildingBlocks.Contracts.Permissions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.BuildingBlocks.Infrastructure.Data.Seeding;

public static class LmsDbContextSeeder
{
    private static readonly Guid DefaultTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid DefaultInstitutionId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid DefaultLibraryId = Guid.Parse("40000000-0000-0000-0000-000000000002");
    private static readonly Guid DefaultBranchId = Guid.Parse("40000000-0000-0000-0000-000000000003");

    public static async Task SeedAsync(LmsDbContext context, ILogger? logger = null)
    {
        await SeedPermissionsAsync(context, logger);
        await SeedRolesAsync(context, logger);
        await SeedRolePermissionsAsync(context, logger);
        await SeedDefaultCategoriesAsync(context, logger);
        await SeedDefaultClassificationsAsync(context, logger);
        await SeedDefaultMembershipTypesAsync(context, logger);
        await SeedDefaultNotificationTemplatesAsync(context, logger);
        await SeedDefaultTenantAsync(context, logger);
        await SeedDefaultUsersAsync(context, logger);
        await SeedDefaultOrganizationAsync(context, logger);
        await SeedDefaultCatalogAsync(context, logger);
        await SeedDefaultMembersAsync(context, logger);
        await SeedDefaultEventsAndResourcesAsync(context, logger);
        await SeedDefaultAuditLogsAsync(context, logger);
        await SeedAnalyticsOperationalHistoryAsync(context, logger);

        await context.SaveChangesAsync();
        logger?.LogInformation("Database reference data seeding completed successfully.");
    }

    private static async Task SeedPermissionsAsync(LmsDbContext context, ILogger? logger)
    {
        var permissions = new List<Permission>
        {
            // Identity & Users
            new(Guid.Parse("10000000-0000-0000-0000-000000000001")) { Code = "Users.View", Name = "View Users", Module = "Identity", Description = "Can view user list and profiles" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000002")) { Code = "Users.Create", Name = "Create Users", Module = "Identity", Description = "Can create new users" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000003")) { Code = "Users.Edit", Name = "Edit Users", Module = "Identity", Description = "Can edit user details" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000004")) { Code = "Users.Delete", Name = "Delete Users", Module = "Identity", Description = "Can delete or deactivate users" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000005")) { Code = "Users.ManageStatus", Name = "Manage User Status", Module = "Identity", Description = "Can activate, deactivate, or lock users" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000006")) { Code = "Users.AssignRole", Name = "Assign User Roles", Module = "Identity", Description = "Can assign or revoke roles from users" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000007")) { Code = "Roles.View", Name = "View Roles", Module = "Identity", Description = "Can view roles and assigned permissions" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000008")) { Code = "Roles.Create", Name = "Create Roles", Module = "Identity", Description = "Can create custom roles" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000009")) { Code = "Roles.Edit", Name = "Edit Roles", Module = "Identity", Description = "Can update role metadata" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000000A")) { Code = "Roles.Delete", Name = "Delete Roles", Module = "Identity", Description = "Can delete custom roles" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000000B")) { Code = "Roles.AssignPermissions", Name = "Assign Permissions to Role", Module = "Identity", Description = "Can modify role permission mappings" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000000C")) { Code = "Roles.Manage", Name = "Manage Roles", Module = "Identity", Description = "Can manage all aspects of roles and permissions" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000000D")) { Code = "Invitations.View", Name = "View Invitations", Module = "Identity", Description = "Can view user invitations" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000000E")) { Code = "Invitations.Create", Name = "Create Invitations", Module = "Identity", Description = "Can invite new users via email" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000000F")) { Code = "Invitations.Revoke", Name = "Revoke Invitations", Module = "Identity", Description = "Can revoke pending invitations" },

            // Organization & Library Hierarchy
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A1")) { Code = "Institutions.View", Name = "View Institutions", Module = "Organization", Description = "Can view institution profiles and details" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A2")) { Code = "Institutions.Create", Name = "Create Institutions", Module = "Organization", Description = "Can create new institutions" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A3")) { Code = "Institutions.Edit", Name = "Edit Institutions", Module = "Organization", Description = "Can modify institution details" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A4")) { Code = "Institutions.Delete", Name = "Delete Institutions", Module = "Organization", Description = "Can deactivate or remove institutions" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A5")) { Code = "Institutions.ManageStatus", Name = "Manage Institution Status", Module = "Organization", Description = "Can activate or suspend institutions" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A6")) { Code = "Libraries.View", Name = "View Libraries", Module = "Organization", Description = "Can view library details and branches" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A7")) { Code = "Libraries.Create", Name = "Create Libraries", Module = "Organization", Description = "Can create libraries under institutions" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A8")) { Code = "Libraries.Edit", Name = "Edit Libraries", Module = "Organization", Description = "Can modify library configuration" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000A9")) { Code = "Libraries.Delete", Name = "Delete Libraries", Module = "Organization", Description = "Can delete unused libraries" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000AA")) { Code = "Libraries.ManageStatus", Name = "Manage Library Status", Module = "Organization", Description = "Can change operational library status" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000AB")) { Code = "Branches.View", Name = "View Branches", Module = "Organization", Description = "Can view branch details and operating hours" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000AC")) { Code = "Branches.Create", Name = "Create Branches", Module = "Organization", Description = "Can create library branches" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000AD")) { Code = "Branches.Edit", Name = "Edit Branches", Module = "Organization", Description = "Can update branch metadata and hours" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000AE")) { Code = "Branches.Delete", Name = "Delete Branches", Module = "Organization", Description = "Can delete unused branches" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000AF")) { Code = "Branches.ManageStatus", Name = "Manage Branch Status", Module = "Organization", Description = "Can activate or close branches" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B0")) { Code = "Organization.ViewHierarchy", Name = "View Organization Hierarchy", Module = "Organization", Description = "Can view the full organizational hierarchy tree" },

            // Catalog
            new(Guid.Parse("10000000-0000-0000-0000-000000000010")) { Code = "Catalog.View", Name = "View Catalog", Module = "Catalog", Description = "Can browse catalog and view bibliographic details" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000011")) { Code = "Catalog.Manage", Name = "Manage Catalog", Module = "Catalog", Description = "Can create and edit catalog items" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B1")) { Code = "Books.View", Name = "View Books", Module = "Catalog", Description = "Can view bibliographic books" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B2")) { Code = "Books.Create", Name = "Create Books", Module = "Catalog", Description = "Can create bibliographic books" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B3")) { Code = "Books.Edit", Name = "Edit Books", Module = "Catalog", Description = "Can edit bibliographic books" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B4")) { Code = "Books.Delete", Name = "Delete Books", Module = "Catalog", Description = "Can delete books" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B5")) { Code = "Books.Archive", Name = "Archive Books", Module = "Catalog", Description = "Can archive books" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B6")) { Code = "Books.Restore", Name = "Restore Books", Module = "Catalog", Description = "Can restore archived books" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B7")) { Code = "Authors.View", Name = "View Authors", Module = "Catalog", Description = "Can view authors" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B8")) { Code = "Authors.Create", Name = "Create Authors", Module = "Catalog", Description = "Can create authors" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000B9")) { Code = "Authors.Edit", Name = "Edit Authors", Module = "Catalog", Description = "Can edit authors" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000BA")) { Code = "Authors.Delete", Name = "Delete Authors", Module = "Catalog", Description = "Can delete authors" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000BB")) { Code = "Publishers.View", Name = "View Publishers", Module = "Catalog", Description = "Can view publishers" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000BC")) { Code = "Publishers.Create", Name = "Create Publishers", Module = "Catalog", Description = "Can create publishers" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000BD")) { Code = "Publishers.Edit", Name = "Edit Publishers", Module = "Catalog", Description = "Can edit publishers" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000BE")) { Code = "Publishers.Delete", Name = "Delete Publishers", Module = "Catalog", Description = "Can delete publishers" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000BF")) { Code = "Categories.View", Name = "View Categories", Module = "Catalog", Description = "Can view categories" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C0")) { Code = "Categories.Manage", Name = "Manage Categories", Module = "Catalog", Description = "Can create and edit categories" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C1")) { Code = "Classifications.View", Name = "View Classifications", Module = "Catalog", Description = "Can view classifications" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C2")) { Code = "Classifications.Manage", Name = "Manage Classifications", Module = "Catalog", Description = "Can create and edit classifications" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C3")) { Code = "Subjects.View", Name = "View Subjects", Module = "Catalog", Description = "Can view subjects" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C4")) { Code = "Subjects.Manage", Name = "Manage Subjects", Module = "Catalog", Description = "Can create and edit subjects" },

            // Inventory
            new(Guid.Parse("10000000-0000-0000-0000-000000000020")) { Code = "Inventory.View", Name = "View Inventory", Module = "Inventory", Description = "Can view book copies and stock status" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000021")) { Code = "Inventory.Manage", Name = "Manage Inventory", Module = "Inventory", Description = "Can add, edit, or dispose copies and run stocktake" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C5")) { Code = "Copies.View", Name = "View Copies", Module = "Inventory", Description = "Can view physical book copies" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C6")) { Code = "Copies.Create", Name = "Create Copies", Module = "Inventory", Description = "Can register physical book copies" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C7")) { Code = "Copies.Edit", Name = "Edit Copies", Module = "Inventory", Description = "Can update physical copy metadata" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C8")) { Code = "Copies.Move", Name = "Move Copies", Module = "Inventory", Description = "Can move copies between locations or branches" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000C9")) { Code = "Copies.UpdateStatus", Name = "Update Copy Status", Module = "Inventory", Description = "Can update copy status" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000CA")) { Code = "Copies.UpdateCondition", Name = "Update Copy Condition", Module = "Inventory", Description = "Can update physical condition" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000CB")) { Code = "Copies.Withdraw", Name = "Withdraw Copies", Module = "Inventory", Description = "Can withdraw or write off copies" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000CC")) { Code = "Copies.Delete", Name = "Delete Copies", Module = "Inventory", Description = "Can soft-delete copies" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000CD")) { Code = "Accessions.View", Name = "View Accessions", Module = "Inventory", Description = "Can view accession records" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000CE")) { Code = "Accessions.Create", Name = "Create Accessions", Module = "Inventory", Description = "Can generate accession numbers" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000CF")) { Code = "Barcodes.View", Name = "View Barcodes", Module = "Inventory", Description = "Can view barcode details" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D0")) { Code = "Barcodes.Manage", Name = "Manage Barcodes", Module = "Inventory", Description = "Can assign or update barcodes" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D1")) { Code = "Locations.View", Name = "View Physical Locations", Module = "Inventory", Description = "Can view physical shelf locations" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D2")) { Code = "Locations.Manage", Name = "Manage Physical Locations", Module = "Inventory", Description = "Can create and edit physical shelf locations" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D3")) { Code = "Stocktakes.View", Name = "View Stocktakes", Module = "Inventory", Description = "Can view stocktake sessions" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D4")) { Code = "Stocktakes.Manage", Name = "Manage Stocktakes", Module = "Inventory", Description = "Can conduct stocktake scans" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D5")) { Code = "Stocktakes.Finalize", Name = "Finalize Stocktakes", Module = "Inventory", Description = "Can reconcile and finalize stocktakes" },

            // Members
            new(Guid.Parse("10000000-0000-0000-0000-000000000030")) { Code = "Members.View", Name = "View Members", Module = "Members", Description = "Can view patron profiles and history" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000031")) { Code = "Members.Manage", Name = "Manage Members", Module = "Members", Description = "Can register and manage member accounts" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000032")) { Code = "Members.Create", Name = "Create Members", Module = "Members", Description = "Can register new members" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000033")) { Code = "Members.Edit", Name = "Edit Members", Module = "Members", Description = "Can edit member profiles" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000034")) { Code = "Members.Delete", Name = "Delete Members", Module = "Members", Description = "Can delete or archive member records" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000035")) { Code = "Members.ManageStatus", Name = "Manage Member Status", Module = "Members", Description = "Can activate, suspend, or deactivate members" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000036")) { Code = "Members.LinkUser", Name = "Link User Account", Module = "Members", Description = "Can link member profile to user identity" },

            // Membership Types & Policies
            new(Guid.Parse("10000000-0000-0000-0000-000000000037")) { Code = "MembershipTypes.View", Name = "View Membership Types", Module = "Membership", Description = "Can view membership type definitions" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000038")) { Code = "MembershipTypes.Manage", Name = "Manage Membership Types", Module = "Membership", Description = "Can configure membership types and borrowing limits" },

            // Library Cards
            new(Guid.Parse("10000000-0000-0000-0000-000000000039")) { Code = "LibraryCards.View", Name = "View Library Cards", Module = "Members", Description = "Can view member cards" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000003A")) { Code = "LibraryCards.Issue", Name = "Issue Library Cards", Module = "Members", Description = "Can issue or reissue library cards" },
            new(Guid.Parse("10000000-0000-0000-0000-00000000003B")) { Code = "LibraryCards.ManageStatus", Name = "Manage Card Status", Module = "Members", Description = "Can mark cards lost, stolen, or expired" },

            // Memberships Lifecycle
            new(Guid.Parse("10000000-0000-0000-0000-00000000003C")) { Code = "Memberships.Renew", Name = "Renew Memberships", Module = "Membership", Description = "Can process membership renewals" },

            // Circulation
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D6")) { Code = "Circulation.View", Name = "View Circulation", Module = "Circulation", Description = "Can view active, overdue, and historical loans" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000040")) { Code = "Circulation.Issue", Name = "Issue Items", Module = "Circulation", Description = "Can check out items to members" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000041")) { Code = "Circulation.Return", Name = "Return Items", Module = "Circulation", Description = "Can check in returned items" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000042")) { Code = "Circulation.Renew", Name = "Renew Items", Module = "Circulation", Description = "Can renew member loans" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D7")) { Code = "Circulation.Manage", Name = "Manage Circulation", Module = "Circulation", Description = "Can manage circulation desk operations and policies" },

            // Reservations
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D8")) { Code = "Reservations.View", Name = "View Reservations", Module = "Reservations", Description = "Can view reservation queues and holds" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000D9")) { Code = "Reservations.Create", Name = "Create Reservations", Module = "Reservations", Description = "Can place title reservations" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000DA")) { Code = "Reservations.Cancel", Name = "Cancel Reservations", Module = "Reservations", Description = "Can cancel active reservations" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000DB")) { Code = "Reservations.Allocate", Name = "Allocate Reservations", Module = "Reservations", Description = "Can allocate available copies to waiting holds" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000DC")) { Code = "Reservations.Fulfill", Name = "Fulfill Reservations", Module = "Reservations", Description = "Can confirm pickup and check out held copies" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000050")) { Code = "Reservations.Manage", Name = "Manage Reservations", Module = "Reservations", Description = "Can configure queue policies and batch sweeps" },

            // Finance
            new(Guid.Parse("10000000-0000-0000-0000-000000000060")) { Code = "Finance.View", Name = "View Finance", Module = "Finance", Description = "Can view fines and payment records" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000061")) { Code = "Finance.Collect", Name = "Collect Payments", Module = "Finance", Description = "Can process fine payments" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000062")) { Code = "Finance.Assess", Name = "Assess Fines", Module = "Finance", Description = "Can assess manual fines and charges" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000063")) { Code = "Finance.Waive", Name = "Waive Fines", Module = "Finance", Description = "Can waive or adjust fines and fees" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000064")) { Code = "Finance.Manage", Name = "Manage Finance", Module = "Finance", Description = "Can configure financial policies and reconciliation" },

            // Procurement
            new(Guid.Parse("10000000-0000-0000-0000-0000000000E1")) { Code = "Procurement.View", Name = "View Procurement", Module = "Procurement", Description = "Can view vendors, purchase requests, orders, and receipts" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000E2")) { Code = "Procurement.Request", Name = "Create Purchase Requests", Module = "Procurement", Description = "Can submit acquisition and purchase requests" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000E3")) { Code = "Procurement.Approve", Name = "Approve Requests & Orders", Module = "Procurement", Description = "Can approve or reject purchase requests and orders" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000E4")) { Code = "Procurement.Order", Name = "Manage Purchase Orders", Module = "Procurement", Description = "Can create and issue purchase orders to suppliers" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000E5")) { Code = "Procurement.Receive", Name = "Receive Shipments", Module = "Procurement", Description = "Can receive goods and register physical copies into inventory" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000E6")) { Code = "Procurement.Manage", Name = "Manage Procurement", Module = "Procurement", Description = "Can configure vendor profiles and procurement policies" },

            // Notifications
            new(Guid.Parse("10000000-0000-0000-0000-0000000000F1")) { Code = "Notifications.View", Name = "View Notifications", Module = "Notifications", Description = "Can view system and personal notifications" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000F2")) { Code = "Notifications.Manage", Name = "Manage Notifications", Module = "Notifications", Description = "Can manage notification dispatch and preferences" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000F3")) { Code = "Notifications.Templates", Name = "Manage Notification Templates", Module = "Notifications", Description = "Can create and edit notification templates" },
            new(Guid.Parse("10000000-0000-0000-0000-0000000000F4")) { Code = "Notifications.Retry", Name = "Retry Failed Notifications", Module = "Notifications", Description = "Can re-queue and retry failed notifications" },

            // Reports & Settings
            new(Guid.Parse("10000000-0000-0000-0000-000000000070")) { Code = "Reports.View", Name = "View Reports", Module = "Reports", Description = "Can generate and view system reports" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000080")) { Code = "Settings.Manage", Name = "Manage Settings", Module = "Settings", Description = "Can configure institution policies and settings" },

            // System
            new(Guid.Parse("10000000-0000-0000-0000-000000000090")) { Code = "System.Audit", Name = "View Audit Logs", Module = "System", Description = "Can view security and operational audit logs" },
            new(Guid.Parse("10000000-0000-0000-0000-000000000091")) { Code = "System.Settings", Name = "Platform Settings", Module = "System", Description = "Can manage platform-wide configuration" }
        };

        foreach (var p in permissions)
        {
            if (!await context.Permissions.AnyAsync(existing => existing.Code == p.Code))
            {
                await context.Permissions.AddAsync(p);
            }
        }

        foreach (var permCode in LMS.BuildingBlocks.Contracts.Permissions.Permissions.GetAllPermissions())
        {
            if (!await context.Permissions.AnyAsync(existing => existing.Code == permCode))
            {
                var parts = permCode.Split('.');
                var module = parts.Length > 0 ? parts[0] : "General";
                var action = parts.Length > 1 ? parts[1] : permCode;
                await context.Permissions.AddAsync(new Permission(Guid.NewGuid())
                {
                    Code = permCode,
                    Name = $"{action} {module}",
                    Module = module,
                    Description = $"Can {action} in {module}"
                });
            }
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(LmsDbContext context, ILogger? logger)
    {
        var roles = new List<Role>
        {
            new(Guid.Parse("20000000-0000-0000-0000-000000000001"))
            {
                Name = "SuperAdmin",
                NormalizedName = "SUPERADMIN",
                Description = "Platform administrator with full global capabilities",
                Scope = "Platform",
                IsSystemRole = true,
                IsActive = true,
                TenantId = null
            },
            new(Guid.Parse("20000000-0000-0000-0000-000000000002"))
            {
                Name = "InstitutionAdmin",
                NormalizedName = "INSTITUTIONADMIN",
                Description = "Institutional administrator with full tenant authority",
                Scope = "Tenant",
                IsSystemRole = true,
                IsActive = true,
                TenantId = null
            },
            new(Guid.Parse("20000000-0000-0000-0000-000000000003"))
            {
                Name = "Librarian",
                NormalizedName = "LIBRARIAN",
                Description = "Library operations staff managing catalog, circulation, and members",
                Scope = "Branch",
                IsSystemRole = true,
                IsActive = true,
                TenantId = null
            },
            new(Guid.Parse("20000000-0000-0000-0000-000000000004"))
            {
                Name = "Member",
                NormalizedName = "MEMBER",
                Description = "Registered library patron with borrowing and reservation capabilities",
                Scope = "Branch",
                IsSystemRole = true,
                IsActive = true,
                TenantId = null
            }
        };

        foreach (var r in roles)
        {
            if (!await context.Roles.AnyAsync(existing => existing.NormalizedName == r.NormalizedName && existing.TenantId == null))
            {
                await context.Roles.AddAsync(r);
            }
        }
    }

    private static async Task SeedRolePermissionsAsync(LmsDbContext context, ILogger? logger)
    {
        var allPermissions = await context.Permissions.ToListAsync();

        // 1. SuperAdmin -> All Permissions
        var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "SUPERADMIN");
        if (superAdminRole != null)
        {
            foreach (var perm in allPermissions)
            {
                if (!await context.RolePermissions.AnyAsync(rp => rp.RoleId == superAdminRole.Id && rp.PermissionId == perm.Id))
                {
                    await context.RolePermissions.AddAsync(new RolePermission(superAdminRole.Id, perm.Id));
                }
            }
        }

        // 2. InstitutionAdmin -> All Tenant-level Permissions (exclude System.*)
        var instAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "INSTITUTIONADMIN");
        if (instAdminRole != null)
        {
            var instPerms = allPermissions.Where(p => !p.Code.StartsWith("System."));
            foreach (var perm in instPerms)
            {
                if (!await context.RolePermissions.AnyAsync(rp => rp.RoleId == instAdminRole.Id && rp.PermissionId == perm.Id))
                {
                    await context.RolePermissions.AddAsync(new RolePermission(instAdminRole.Id, perm.Id));
                }
            }
        }

        // 3. Librarian -> Catalog, Inventory, Members, Circulation, Reservations, Finance, Reports
        var librarianRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "LIBRARIAN");
        if (librarianRole != null)
        {
            var librarianPrefixes = new[] { "Catalog.", "Books.", "Authors.", "Publishers.", "Categories.", "Classifications.", "Subjects.", "Inventory.", "Copies.", "Accessions.", "Barcodes.", "Locations.", "Stocktakes.", "Members.", "MembershipTypes.", "LibraryCards.", "Memberships.", "Circulation.", "Reservations.", "Finance.", "Procurement.", "Notifications.", "Reports.", "Branches.View", "Libraries.View", "Institutions.View", "Organization.ViewHierarchy" };
            var librarianPerms = allPermissions.Where(p => librarianPrefixes.Any(pre => p.Code.StartsWith(pre)));
            foreach (var perm in librarianPerms)
            {
                if (!await context.RolePermissions.AnyAsync(rp => rp.RoleId == librarianRole.Id && rp.PermissionId == perm.Id))
                {
                    await context.RolePermissions.AddAsync(new RolePermission(librarianRole.Id, perm.Id));
                }
            }
        }

        // 4. Member -> Catalog.View, Books.View, Reservations.Manage
        var memberRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "MEMBER");
        if (memberRole != null)
        {
            var memberPermCodes = new[] { 
                "Catalog.View", "Books.View", "Reservations.View", "Reservations.Create", "Reservations.Cancel", "Reservations.Manage", 
                "Finance.View", "Notifications.View", "Digital.View", "Events.View", "Search.Global", "Search.Advanced" 
            };
            var memberPerms = allPermissions.Where(p => memberPermCodes.Contains(p.Code));
            foreach (var perm in memberPerms)
            {
                if (!await context.RolePermissions.AnyAsync(rp => rp.RoleId == memberRole.Id && rp.PermissionId == perm.Id))
                {
                    await context.RolePermissions.AddAsync(new RolePermission(memberRole.Id, perm.Id));
                }
            }
        }
    }

    private static async Task SeedDefaultCategoriesAsync(LmsDbContext context, ILogger? logger)
    {
        var categories = new List<(string Code, string Name, string Description)>
        {
            ("CS", "Computer Science & IT", "Software engineering, networking, artificial intelligence"),
            ("SCI", "Natural Sciences", "Physics, chemistry, biology, mathematics"),
            ("LIT", "Literature & Fiction", "Novels, poetry, drama, classical works"),
            ("HIST", "History & Geography", "World history, regional studies, geography, biographies"),
            ("BUS", "Business & Economics", "Management, finance, accounting, entrepreneurship"),
            ("MED", "Medicine & Health", "Clinical medicine, nursing, public health, pharmacology"),
            ("ENG", "Engineering & Technology", "Civil, electrical, mechanical, and aerospace engineering"),
            ("LAW", "Law & Political Science", "Constitutional law, jurisprudence, international relations")
        };

        foreach (var (code, name, desc) in categories)
        {
            if (!await context.Categories.IgnoreQueryFilters().AnyAsync(c => c.Code == code))
            {
                await context.Categories.AddAsync(new Category
                {
                    TenantId = DefaultTenantId,
                    Code = code,
                    Name = name,
                    Description = desc
                });
            }
        }
    }

    private static async Task SeedDefaultClassificationsAsync(LmsDbContext context, ILogger? logger)
    {
        var classifications = new List<(string System, string Code, string Description)>
        {
            ("DDC", "000", "Computer science, information & general works"),
            ("DDC", "100", "Philosophy & psychology"),
            ("DDC", "200", "Religion"),
            ("DDC", "300", "Social sciences"),
            ("DDC", "400", "Language"),
            ("DDC", "500", "Pure Science"),
            ("DDC", "600", "Technology and applied sciences"),
            ("DDC", "700", "Arts & recreation"),
            ("DDC", "800", "Literature"),
            ("DDC", "900", "History & geography")
        };

        foreach (var (system, code, desc) in classifications)
        {
            if (!await context.Classifications.IgnoreQueryFilters().AnyAsync(c => c.System == system && c.Code == code))
            {
                await context.Classifications.AddAsync(new Classification
                {
                    TenantId = DefaultTenantId,
                    System = system,
                    Code = code,
                    Description = desc
                });
            }
        }
    }

    private static async Task SeedDefaultMembershipTypesAsync(LmsDbContext context, ILogger? logger)
    {
        var types = new List<MembershipType>
        {
            new()
            {
                TenantId = DefaultTenantId,
                Name = "Standard Patron",
                Code = "STANDARD",
                Description = "General public patron membership",
                MaxSimultaneousLoans = 5,
                LoanPeriodDays = 14,
                GracePeriodDays = 2,
                MaxRenewalCount = 2,
                DailyFineAmount = 0.50m,
                MaxFineThreshold = 20.00m,
                RequiresApproval = false,
                IsActive = true
            },
            new()
            {
                TenantId = DefaultTenantId,
                Name = "Student",
                Code = "STUDENT",
                Description = "Academic student member with extended loan privileges",
                MaxSimultaneousLoans = 10,
                LoanPeriodDays = 21,
                GracePeriodDays = 3,
                MaxRenewalCount = 3,
                DailyFineAmount = 0.25m,
                MaxFineThreshold = 15.00m,
                RequiresApproval = true,
                IsActive = true
            },
            new()
            {
                TenantId = DefaultTenantId,
                Name = "Faculty & Staff",
                Code = "FACULTY",
                Description = "Academic faculty, researchers, and teaching staff",
                MaxSimultaneousLoans = 25,
                LoanPeriodDays = 90,
                GracePeriodDays = 7,
                MaxRenewalCount = 5,
                DailyFineAmount = 0.00m,
                MaxFineThreshold = 50.00m,
                RequiresApproval = true,
                IsActive = true
            }
        };

        foreach (var t in types)
        {
            if (!await context.MembershipTypes.IgnoreQueryFilters().AnyAsync(mt => mt.Code == t.Code))
            {
                await context.MembershipTypes.AddAsync(t);
            }
        }
    }

    private static async Task SeedDefaultNotificationTemplatesAsync(LmsDbContext context, ILogger? logger)
    {
        var templates = new List<NotificationTemplate>
        {
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "LOAN_DUE_REMINDER",
                Name = "Loan Due Reminder",
                Channel = "Email",
                SubjectTemplate = "Reminder: Your book is due soon",
                BodyTemplate = "Dear {{MemberName}}, your borrowed book '{{BookTitle}}' is due on {{DueDate}}. Please return or renew it before the due date to avoid fines.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "LOAN_OVERDUE_NOTICE",
                Name = "Overdue Loan Notice",
                Channel = "Email",
                SubjectTemplate = "OVERDUE NOTICE: Immediate Return Required",
                BodyTemplate = "Dear {{MemberName}}, your loan for '{{BookTitle}}' is overdue since {{DueDate}}. Daily fines are accruing. Please return the book immediately.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "HOLD_AVAILABLE",
                Name = "Hold Available for Pickup",
                Channel = "Email",
                SubjectTemplate = "Your reserved book is ready for pickup!",
                BodyTemplate = "Dear {{MemberName}}, '{{BookTitle}}' is now ready for pickup at {{BranchName}}. Please collect your item by {{ExpiryDate}}.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "HOLD_EXPIRING",
                Name = "Reservation Expiring Soon",
                Channel = "Email",
                SubjectTemplate = "Alert: Your reservation expires soon",
                BodyTemplate = "Dear {{MemberName}}, your reservation for '{{BookTitle}}' at {{BranchName}} will expire on {{ExpiryDate}}. Unclaimed holds will be cancelled.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "FINE_ASSESSED",
                Name = "Fine Assessment Notice",
                Channel = "Email",
                SubjectTemplate = "Notice of Library Fine Assessment",
                BodyTemplate = "Dear {{MemberName}}, a fine of {{Amount}} {{Currency}} has been assessed on your account for: {{Reason}}.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "PAYMENT_RECEIPT",
                Name = "Fine Payment Receipt",
                Channel = "Email",
                SubjectTemplate = "Receipt for Library Payment #{{ReceiptNumber}}",
                BodyTemplate = "Dear {{MemberName}}, thank you for your payment of {{Amount}} {{Currency}} on {{PaymentDate}}. Outstanding balance: {{RemainingBalance}} {{Currency}}.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "MEMBERSHIP_EXPIRING",
                Name = "Membership Renewal Reminder",
                Channel = "Email",
                SubjectTemplate = "Your Library Membership is Expiring Soon",
                BodyTemplate = "Dear {{MemberName}}, your library membership will expire on {{ExpiryDate}}. Please visit a library branch or contact staff to renew your card.",
                IsActive = true
            },
            new()
            {
                TenantId = Guid.Empty,
                TemplateCode = "PROCUREMENT_ORDER_SUBMITTED",
                Name = "Purchase Order Placed",
                Channel = "Email",
                SubjectTemplate = "Purchase Order {{OrderNumber}} Placed",
                BodyTemplate = "Purchase Order {{OrderNumber}} has been submitted to {{VendorName}} with estimated delivery by {{ExpectedDate}}.",
                IsActive = true
            }
        };

        foreach (var t in templates)
        {
            if (!await context.NotificationTemplates.AnyAsync(nt => nt.TemplateCode == t.TemplateCode && nt.TenantId == Guid.Empty))
            {
                await context.NotificationTemplates.AddAsync(t);
            }
        }
    }

    private static async Task SeedDefaultTenantAsync(LmsDbContext context, ILogger? logger)
    {
        if (!await context.Tenants.IgnoreQueryFilters().AnyAsync(t => t.Id == DefaultTenantId))
        {
            var tenant = new Tenant(DefaultTenantId)
            {
                Code = "default",
                Name = "Default Institution Library",
                SubscriptionPlan = "Enterprise",
                Status = "Active",
                AdminEmail = "admin@lms.local",
                CustomDomain = "default.lms.domain.com",
                ContactPhone = "+1-555-0100",
                MaxBranchesAllowed = 10,
                MaxMembersAllowed = 10000,
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Tenants.AddAsync(tenant);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedDefaultUsersAsync(LmsDbContext context, ILogger? logger)
    {
        var hasher = new PasswordHasher<User>();

        // 1. SuperAdmin (Platform Admin)
        var superAdminEmail = "admin@lms.local";
        var superAdminId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == "ADMIN@LMS.LOCAL"))
        {
            var adminUser = new User(superAdminId)
            {
                TenantId = null,
                Username = "admin",
                NormalizedUsername = "ADMIN",
                Email = superAdminEmail,
                NormalizedEmail = "ADMIN@LMS.LOCAL",
                FirstName = "System",
                LastName = "Administrator",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123456");
            await context.Users.AddAsync(adminUser);

            var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "SUPERADMIN");
            if (superAdminRole != null)
            {
                await context.UserRoles.AddAsync(new UserRole(adminUser.Id, superAdminRole.Id, null));
            }
        }

        // 1b. Bengaltex SuperAdmin (Custom User)
        var bengaltexEmail = "admin@bengaltex.com";
        var bengaltexId = Guid.Parse("30000000-0000-0000-0000-000000000005");
        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == "ADMIN@BENGALTEX.COM"))
        {
            var bengaltexUser = new User(bengaltexId)
            {
                TenantId = null,
                Username = "bengaladmin",
                NormalizedUsername = "BENGALADMIN",
                Email = bengaltexEmail,
                NormalizedEmail = "ADMIN@BENGALTEX.COM",
                FirstName = "Tanvir",
                LastName = "Ahmed",
                PhoneNumber = "+880 1712-345678",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            bengaltexUser.PasswordHash = hasher.HashPassword(bengaltexUser, "Admin@123456");
            await context.Users.AddAsync(bengaltexUser);

            var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "SUPERADMIN");
            if (superAdminRole != null)
            {
                await context.UserRoles.AddAsync(new UserRole(bengaltexUser.Id, superAdminRole.Id, null));
            }
        }

        // 2. Institution Admin
        var instAdminEmail = "instadmin@lms.local";
        var instAdminId = Guid.Parse("30000000-0000-0000-0000-000000000002");
        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == "INSTADMIN@LMS.LOCAL"))
        {
            var instUser = new User(instAdminId)
            {
                TenantId = DefaultTenantId,
                Username = "instadmin",
                NormalizedUsername = "INSTADMIN",
                Email = instAdminEmail,
                NormalizedEmail = "INSTADMIN@LMS.LOCAL",
                FirstName = "Institution",
                LastName = "Manager",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            instUser.PasswordHash = hasher.HashPassword(instUser, "Admin@123456");
            await context.Users.AddAsync(instUser);

            var instRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "INSTITUTIONADMIN");
            if (instRole != null)
            {
                await context.UserRoles.AddAsync(new UserRole(instUser.Id, instRole.Id, DefaultTenantId));
            }
        }

        // 3. Librarian
        var librarianEmail = "librarian@lms.local";
        var librarianId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == "LIBRARIAN@LMS.LOCAL"))
        {
            var libUser = new User(librarianId)
            {
                TenantId = DefaultTenantId,
                BranchId = DefaultBranchId,
                Username = "librarian",
                NormalizedUsername = "LIBRARIAN",
                Email = librarianEmail,
                NormalizedEmail = "LIBRARIAN@LMS.LOCAL",
                FirstName = "Sarah",
                LastName = "Jenkins",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            libUser.PasswordHash = hasher.HashPassword(libUser, "Librarian@123456");
            await context.Users.AddAsync(libUser);

            var libRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "LIBRARIAN");
            if (libRole != null)
            {
                await context.UserRoles.AddAsync(new UserRole(libUser.Id, libRole.Id, DefaultTenantId));
            }
        }

        // 4. Member
        var memberEmail = "member@lms.local";
        var memberId = Guid.Parse("30000000-0000-0000-0000-000000000004");
        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == "MEMBER@LMS.LOCAL"))
        {
            var memUser = new User(memberId)
            {
                TenantId = DefaultTenantId,
                BranchId = DefaultBranchId,
                Username = "member",
                NormalizedUsername = "MEMBER",
                Email = memberEmail,
                NormalizedEmail = "MEMBER@LMS.LOCAL",
                FirstName = "Alex",
                LastName = "Rivers",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            memUser.PasswordHash = hasher.HashPassword(memUser, "Member@123456");
            await context.Users.AddAsync(memUser);

            var memRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "MEMBER");
            if (memRole != null)
            {
                await context.UserRoles.AddAsync(new UserRole(memUser.Id, memRole.Id, DefaultTenantId));
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDefaultOrganizationAsync(LmsDbContext context, ILogger? logger)
    {
        if (!await context.Institutions.IgnoreQueryFilters().AnyAsync(i => i.Id == DefaultInstitutionId))
        {
            var inst = new Institution(DefaultInstitutionId, DefaultTenantId)
            {
                Code = "INST-001",
                Name = "Central Metropolitan University",
                Type = "University",
                Description = "Premier academic and research university",
                Address = "100 University Avenue",
                City = "Metropolis",
                Country = "United States",
                ContactEmail = "contact@cmu.edu",
                PhoneNumber = "+1-555-0199",
                Status = "Active",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Institutions.AddAsync(inst);
        }

        if (!await context.Libraries.IgnoreQueryFilters().AnyAsync(l => l.Id == DefaultLibraryId))
        {
            var lib = new Library(DefaultLibraryId, DefaultTenantId)
            {
                InstitutionId = DefaultInstitutionId,
                Code = "LIB-CENTRAL",
                Name = "Metropolitan Central Library",
                Type = "Central",
                Description = "Main campus library repository and study center",
                Address = "100 University Ave, Building A",
                Email = "library@cmu.edu",
                PhoneNumber = "+1-555-0198",
                Status = "Active",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Libraries.AddAsync(lib);
        }

        if (!await context.Branches.IgnoreQueryFilters().AnyAsync(b => b.Id == DefaultBranchId))
        {
            var branch = new Branch(DefaultBranchId, DefaultTenantId)
            {
                InstitutionId = DefaultInstitutionId,
                LibraryId = DefaultLibraryId,
                Code = "BR-MAIN",
                Name = "Main Campus Branch",
                Address = "100 University Ave, 1st Floor",
                Email = "mainbranch@cmu.edu",
                PhoneNumber = "+1-555-0197",
                IsMainBranch = true,
                Status = "Active",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Branches.AddAsync(branch);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDefaultCatalogAsync(LmsDbContext context, ILogger? logger)
    {
        // 1. Authors
        var authorMartin = new Author(Guid.Parse("50000000-0000-0000-0000-000000000001"), DefaultTenantId)
        {
            FullName = "Robert C. Martin",
            Biography = "Known as 'Uncle Bob', co-author of Agile Manifesto and author of Clean Code series.",
            Nationality = "American",
            BirthYear = 1952,
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        var authorFowler = new Author(Guid.Parse("50000000-0000-0000-0000-000000000002"), DefaultTenantId)
        {
            FullName = "Martin Fowler",
            Biography = "Chief Scientist at ThoughtWorks, author of books on software architecture and refactoring.",
            Nationality = "British",
            BirthYear = 1963,
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        var authorHunt = new Author(Guid.Parse("50000000-0000-0000-0000-000000000003"), DefaultTenantId)
        {
            FullName = "Andrew Hunt",
            Biography = "Author of The Pragmatic Programmer and agile development practitioner.",
            Nationality = "American",
            BirthYear = 1964,
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        foreach (var a in new[] { authorMartin, authorFowler, authorHunt })
        {
            if (!await context.Authors.IgnoreQueryFilters().AnyAsync(x => x.Id == a.Id))
            {
                await context.Authors.AddAsync(a);
            }
        }

        // 2. Publishers
        var pubPrentice = new Publisher(Guid.Parse("60000000-0000-0000-0000-000000000001"), DefaultTenantId)
        {
            Name = "Prentice Hall",
            Code = "PUB-PH",
            Address = "Upper Saddle River, New Jersey",
            Country = "United States",
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        var pubAddison = new Publisher(Guid.Parse("60000000-0000-0000-0000-000000000002"), DefaultTenantId)
        {
            Name = "Addison-Wesley Professional",
            Code = "PUB-AW",
            Address = "Boston, Massachusetts",
            Country = "United States",
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        foreach (var p in new[] { pubPrentice, pubAddison })
        {
            if (!await context.Publishers.IgnoreQueryFilters().AnyAsync(x => x.Id == p.Id))
            {
                await context.Publishers.AddAsync(p);
            }
        }

        await context.SaveChangesAsync();

        // Find Category & Classification
        var csCategory = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Code == "CS");
        var ddc000 = await context.Classifications.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Code == "000");

        // 3. Books
        var books = new List<(Guid Id, string Title, string Subtitle, string ISBN, int Year, int Pages, Guid AuthorId, Guid PublisherId)>
        {
            (
                Guid.Parse("70000000-0000-0000-0000-000000000001"),
                "Clean Architecture",
                "A Craftsman's Guide to Software Structure and Design",
                "978-0134494166",
                2017,
                432,
                authorMartin.Id,
                pubPrentice.Id
            ),
            (
                Guid.Parse("70000000-0000-0000-0000-000000000002"),
                "Clean Code",
                "A Handbook of Agile Software Craftsmanship",
                "978-0132350884",
                2008,
                464,
                authorMartin.Id,
                pubPrentice.Id
            ),
            (
                Guid.Parse("70000000-0000-0000-0000-000000000003"),
                "Refactoring",
                "Improving the Design of Existing Code (2nd Edition)",
                "978-0134757599",
                2018,
                448,
                authorFowler.Id,
                pubAddison.Id
            ),
            (
                Guid.Parse("70000000-0000-0000-0000-000000000004"),
                "The Pragmatic Programmer",
                "Your Journey To Mastery (20th Anniversary Edition)",
                "978-0135957059",
                2019,
                352,
                authorHunt.Id,
                pubAddison.Id
            )
        };

        int copyIdx = 1;
        foreach (var b in books)
        {
            if (!await context.Books.IgnoreQueryFilters().AnyAsync(x => x.Id == b.Id))
            {
                var book = new Book(b.Id, DefaultTenantId)
                {
                    Title = b.Title,
                    Subtitle = b.Subtitle,
                    ISBN13 = b.ISBN,
                    PublicationYear = b.Year,
                    PageCount = b.Pages,
                    Language = "English",
                    Description = $"{b.Title}: {b.Subtitle}. Essential reading for modern software engineers.",
                    PublisherId = b.PublisherId,
                    CategoryId = csCategory?.Id,
                    ClassificationId = ddc000?.Id,
                    ClassificationNumber = "005.1",
                    Status = "Active",
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                };
                await context.Books.AddAsync(book);

                // BookAuthor
                await context.BookAuthors.AddAsync(new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = b.AuthorId,
                    OrderIndex = 1,
                    Role = "Primary"
                });

                // Seed 2 copies per book
                for (int c = 1; c <= 2; c++)
                {
                    var copy = new BookCopy(Guid.NewGuid(), DefaultTenantId)
                    {
                        BookId = book.Id,
                        BranchId = DefaultBranchId,
                        AccessionNumber = $"ACC-{copyIdx:D5}",
                        Barcode = $"BC{copyIdx:D6}",
                        Status = "Available",
                        Condition = "Good",
                        Price = 49.99m,
                        AcquisitionDate = DateTime.UtcNow.AddMonths(-3),
                        AcquisitionSource = "Direct Purchase",
                        IsActive = true,
                        CreatedAtUtc = DateTime.UtcNow
                    };
                    await context.BookCopies.AddAsync(copy);
                    copyIdx++;
                }
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDefaultMembersAsync(LmsDbContext context, ILogger? logger)
    {
        var standardType = await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Code == "STANDARD")
            ?? await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync();

        if (standardType == null) return;

        // 1. Member profile for admin@lms.local (SuperAdmin patron self-service)
        var adminUser = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.NormalizedEmail == "ADMIN@LMS.LOCAL");
        if (adminUser != null && !await context.Members.IgnoreQueryFilters().AnyAsync(m => m.Email == "admin@lms.local"))
        {
            var adminMember = new Member(Guid.Parse("40000000-0000-0000-0000-000000000001"), DefaultTenantId)
            {
                UserId = adminUser.Id,
                InstitutionId = DefaultInstitutionId,
                BranchId = DefaultBranchId,
                MembershipTypeId = standardType.Id,
                MembershipNumber = "MEM-ADMIN-001",
                FirstName = "System",
                LastName = "Administrator",
                Email = "admin@lms.local",
                PhoneNumber = "+1-555-0100",
                MemberCategory = "Staff",
                Status = "Active",
                MembershipStartDate = DateTime.UtcNow.AddMonths(-6),
                MembershipExpiryDate = DateTime.UtcNow.AddYears(2),
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Members.AddAsync(adminMember);

            if (!await context.LibraryCards.IgnoreQueryFilters().AnyAsync(c => c.Barcode == "BC-ADMIN-001"))
            {
                await context.LibraryCards.AddAsync(new LibraryCard(DefaultTenantId)
                {
                    MemberId = adminMember.Id,
                    CardNumber = "CARD-ADMIN-001",
                    Barcode = "BC-ADMIN-001",
                    Status = "Active",
                    IssueDate = DateTime.UtcNow.AddMonths(-6),
                    ExpiryDate = DateTime.UtcNow.AddYears(2)
                });
            }
        }

        // 2. Member profile for member@lms.local
        var patronUser = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.NormalizedEmail == "MEMBER@LMS.LOCAL");
        if (patronUser != null && !await context.Members.IgnoreQueryFilters().AnyAsync(m => m.Email == "member@lms.local"))
        {
            var patronMember = new Member(Guid.Parse("40000000-0000-0000-0000-000000000002"), DefaultTenantId)
            {
                UserId = patronUser.Id,
                InstitutionId = DefaultInstitutionId,
                BranchId = DefaultBranchId,
                MembershipTypeId = standardType.Id,
                MembershipNumber = "MEM-PATRON-001",
                FirstName = "Alex",
                LastName = "Rivers",
                Email = "member@lms.local",
                PhoneNumber = "+1-555-0104",
                MemberCategory = "Student",
                Status = "Active",
                MembershipStartDate = DateTime.UtcNow.AddMonths(-3),
                MembershipExpiryDate = DateTime.UtcNow.AddYears(1),
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Members.AddAsync(patronMember);

            if (!await context.LibraryCards.IgnoreQueryFilters().AnyAsync(c => c.Barcode == "BC-PATRON-001"))
            {
                await context.LibraryCards.AddAsync(new LibraryCard(DefaultTenantId)
                {
                    MemberId = patronMember.Id,
                    CardNumber = "CARD-PATRON-001",
                    Barcode = "BC-PATRON-001",
                    Status = "Active",
                    IssueDate = DateTime.UtcNow.AddMonths(-3),
                    ExpiryDate = DateTime.UtcNow.AddYears(1)
                });
            }
        }

        // 3. Bangladeshi Member Profiles (Bengaltex & Local Community)
        var bengaltexUser = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.NormalizedEmail == "ADMIN@BENGALTEX.COM");
        var facultyType = await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Code == "FACULTY") ?? standardType;
        var studentType = await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Code == "STUDENT") ?? standardType;

        if (bengaltexUser != null && !await context.Members.IgnoreQueryFilters().AnyAsync(m => m.Email == "admin@bengaltex.com"))
        {
            var tanvirMember = new Member(Guid.Parse("40000000-0000-0000-0000-000000000005"), DefaultTenantId)
            {
                UserId = bengaltexUser.Id,
                InstitutionId = DefaultInstitutionId,
                BranchId = DefaultBranchId,
                MembershipTypeId = facultyType.Id,
                MembershipNumber = "MEM-BD-1001",
                FirstName = "Tanvir",
                LastName = "Ahmed",
                Email = "admin@bengaltex.com",
                PhoneNumber = "+880 1712-345678",
                Address = "House #42, Road #11, Banani, Dhaka-1213, Bangladesh",
                MemberCategory = "Faculty",
                Status = "Active",
                MembershipStartDate = DateTime.UtcNow.AddMonths(-3),
                MembershipExpiryDate = DateTime.UtcNow.AddYears(1),
                TotalActiveLoans = 1,
                OverdueLoansCount = 0,
                OutstandingFineBalance = 0.00m,
                CreatedAtUtc = DateTime.UtcNow
            };
            await context.Members.AddAsync(tanvirMember);

            if (!await context.LibraryCards.IgnoreQueryFilters().AnyAsync(c => c.Barcode == "BC-BD-1001"))
            {
                await context.LibraryCards.AddAsync(new LibraryCard(DefaultTenantId)
                {
                    MemberId = tanvirMember.Id,
                    CardNumber = "CARD-BD-1001",
                    Barcode = "BC-BD-1001",
                    Status = "Active",
                    IssueDate = DateTime.UtcNow.AddMonths(-3),
                    ExpiryDate = DateTime.UtcNow.AddYears(1)
                });
            }
        }

        // Additional Bangladeshi Community Members
        var bdMembers = new[]
        {
            (Id: Guid.Parse("40000000-0000-0000-0000-000000000006"), FName: "Rahim", LName: "Chowdhury", Email: "rahim.chowdhury@bengaltex.com", Phone: "+880 1819-234567", Addr: "House #14, Road #4/A, Dhanmondi, Dhaka-1209, Bangladesh", Cat: "Researcher", Num: "MEM-BD-1002", Barcode: "BC-BD-1002", MType: standardType.Id),
            (Id: Guid.Parse("40000000-0000-0000-0000-000000000007"), FName: "Nusrat", LName: "Jahan", Email: "nusrat.jahan@bengaltex.com", Phone: "+880 1914-567890", Addr: "Sector 7, Road 18, Uttara, Dhaka-1230, Bangladesh", Cat: "Student", Num: "MEM-BD-1003", Barcode: "BC-BD-1003", MType: studentType.Id),
            (Id: Guid.Parse("40000000-0000-0000-0000-000000000008"), FName: "Md. Rafiqul", LName: "Islam", Email: "rafiq.islam@bengaltex.com", Phone: "+880 1515-678901", Addr: "Faculty Quarter, Shahbagh, Dhaka-1000, Bangladesh", Cat: "Faculty", Num: "MEM-BD-1004", Barcode: "BC-BD-1004", MType: facultyType.Id),
            (Id: Guid.Parse("40000000-0000-0000-0000-000000000009"), FName: "Sadia", LName: "Sultana", Email: "sadia.sultana@bengaltex.com", Phone: "+880 1612-890123", Addr: "Block C, Bashundhara R/A, Dhaka-1229, Bangladesh", Cat: "Student", Num: "MEM-BD-1005", Barcode: "BC-BD-1005", MType: studentType.Id)
        };

        foreach (var m in bdMembers)
        {
            if (!await context.Members.IgnoreQueryFilters().AnyAsync(mem => mem.Email == m.Email))
            {
                var member = new Member(m.Id, DefaultTenantId)
                {
                    InstitutionId = DefaultInstitutionId,
                    BranchId = DefaultBranchId,
                    MembershipTypeId = m.MType,
                    MembershipNumber = m.Num,
                    FirstName = m.FName,
                    LastName = m.LName,
                    Email = m.Email,
                    PhoneNumber = m.Phone,
                    Address = m.Addr,
                    MemberCategory = m.Cat,
                    Status = "Active",
                    MembershipStartDate = DateTime.UtcNow.AddMonths(-2),
                    MembershipExpiryDate = DateTime.UtcNow.AddYears(1),
                    CreatedAtUtc = DateTime.UtcNow
                };
                await context.Members.AddAsync(member);

                if (!await context.LibraryCards.IgnoreQueryFilters().AnyAsync(c => c.Barcode == m.Barcode))
                {
                    await context.LibraryCards.AddAsync(new LibraryCard(DefaultTenantId)
                    {
                        MemberId = member.Id,
                        CardNumber = $"CARD-{m.Num}",
                        Barcode = m.Barcode,
                        Status = "Active",
                        IssueDate = DateTime.UtcNow.AddMonths(-2),
                        ExpiryDate = DateTime.UtcNow.AddYears(1)
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDefaultEventsAndResourcesAsync(LmsDbContext context, ILogger? logger)
    {
        // 1. Digital Resource
        if (!await context.DigitalResources.IgnoreQueryFilters().AnyAsync(d => d.Title.Contains("Clean Architecture")))
        {
            await context.DigitalResources.AddAsync(new DigitalResource(Guid.Parse("80000000-0000-0000-0000-000000000001"), DefaultTenantId)
            {
                BranchId = DefaultBranchId,
                InstitutionId = DefaultInstitutionId,
                Title = "Clean Architecture & Enterprise Patterns",
                Subtitle = "Guide to Modern Software Design and Multi-Tenant Systems",
                AuthorName = "Robert C. Martin",
                PublisherName = "Prentice Hall",
                PublicationYear = 2024,
                Language = "English",
                Description = "Digital edition for university patrons covering clean architecture, domain modeling, and robust cloud services.",
                ResourceType = "EBook",
                Category = "Computer Science",
                Subject = "Software Architecture",
                FileFormat = "PDF",
                FileSizeBytes = 12582912,
                StorageKey = "digital/books/clean-architecture.pdf",
                AccessPolicy = "Public",
                Status = "Published",
                IsActive = true,
                ViewCount = 142,
                DownloadCount = 58,
                PublishedAtUtc = DateTime.UtcNow.AddMonths(-1)
            });
        }

        // 2. Library Event
        if (!await context.LibraryEvents.IgnoreQueryFilters().AnyAsync(e => e.Title.Contains("Software Architecture")))
        {
            await context.LibraryEvents.AddAsync(new LibraryEvent(Guid.Parse("80000000-0000-0000-0000-000000000002"), DefaultTenantId)
            {
                BranchId = DefaultBranchId,
                Title = "Modern Software Architecture Symposium 2026",
                Description = "Join faculty, students, and guest architects discussing microservices, clean architecture, and cloud scalability.",
                Category = "Workshop",
                EventType = "InPerson",
                Venue = "Central Library Auditorium, 2nd Floor",
                OrganizerName = "Department of Computer Science",
                StartDateTimeUtc = DateTime.UtcNow.AddDays(7),
                EndDateTimeUtc = DateTime.UtcNow.AddDays(7).AddHours(3),
                RegistrationOpenDateUtc = DateTime.UtcNow.AddDays(-10),
                RegistrationCloseDateUtc = DateTime.UtcNow.AddDays(6),
                MaxCapacity = 100,
                Status = "Published",
                IsPublic = true,
                IsRegistrationRequired = true,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        // 3. Reading Program
        if (!await context.ReadingPrograms.IgnoreQueryFilters().AnyAsync(r => r.Title.Contains("Reading Challenge")))
        {
            await context.ReadingPrograms.AddAsync(new ReadingProgram(Guid.Parse("80000000-0000-0000-0000-000000000003"), DefaultTenantId)
            {
                BranchId = DefaultBranchId,
                Title = "2026 Semester Reading Challenge",
                Description = "Expand your technical and literary horizon by reading and logging 10 books this semester.",
                GoalType = "BooksCount",
                TargetGoal = 10,
                StartDateUtc = DateTime.UtcNow.AddDays(-14),
                EndDateUtc = DateTime.UtcNow.AddDays(75),
                Status = "Active",
                EnrolledMembersCount = 24,
                CompletedMembersCount = 3,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDefaultAuditLogsAsync(LmsDbContext context, ILogger? logger)
    {
        if (await context.AuditLogs.IgnoreQueryFilters().AnyAsync())
        {
            return;
        }

        logger?.LogInformation("Seeding default audit trail records...");
        var now = DateTime.UtcNow;
        var adminUserId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        var bengalAdminId = Guid.Parse("30000000-0000-0000-0000-000000000005");
        var librarianId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        var instAdminId = Guid.Parse("30000000-0000-0000-0000-000000000002");

        var logs = new List<AuditLog>
        {
            new()
            {
                TenantId = DefaultTenantId,
                UserId = adminUserId,
                UserName = "admin@lms.local",
                Action = "Login",
                EntityType = "User",
                EntityId = adminUserId.ToString(),
                NewValuesJson = "{\"event\":\"AdminSignIn\",\"role\":\"SuperAdmin\",\"location\":\"Dhaka, Bangladesh\"}",
                IpAddress = "103.145.72.18",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/131.0.0.0",
                TimestampUtc = now.AddMinutes(-12),
                CreatedAtUtc = now.AddMinutes(-12)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = bengalAdminId,
                UserName = "admin@bengaltex.com",
                Action = "Update",
                EntityType = "Member",
                EntityId = "40000000-0000-0000-0000-000000000005",
                OldValuesJson = "{\"fullName\":\"Bengaltex Administrator\",\"city\":\"N/A\",\"phone\":\"+1-555-0100\"}",
                NewValuesJson = "{\"fullName\":\"Tanvir Ahmed\",\"city\":\"Dhaka-1213, Bangladesh\",\"phone\":\"+880 1711-842109\"}",
                IpAddress = "103.108.140.22",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/131.0.0.0",
                TimestampUtc = now.AddMinutes(-38),
                CreatedAtUtc = now.AddMinutes(-38)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = librarianId,
                UserName = "librarian@lms.local",
                Action = "Create",
                EntityType = "Loan",
                EntityId = "7178E98D-A858-496B-A7CA-99CA996C580C",
                NewValuesJson = "{\"memberNumber\":\"MEM-BD-1001\",\"bookTitle\":\"Clean Architecture\",\"dueDays\":14,\"status\":\"Active\"}",
                IpAddress = "103.145.72.45",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Edg/131.0.0.0",
                TimestampUtc = now.AddHours(-2),
                CreatedAtUtc = now.AddHours(-2)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = instAdminId,
                UserName = "instadmin@lms.local",
                Action = "LibraryPolicyUpdated",
                EntityType = "SystemSetting",
                EntityId = "circulation.max_active_loans",
                OldValuesJson = "{\"maxLoans\":3,\"loanDurationDays\":14,\"finePerDayBDT\":10}",
                NewValuesJson = "{\"maxLoans\":5,\"loanDurationDays\":21,\"finePerDayBDT\":15}",
                IpAddress = "103.145.72.19",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/131.0.0.0",
                TimestampUtc = now.AddHours(-5),
                CreatedAtUtc = now.AddHours(-5)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = adminUserId,
                UserName = "admin@lms.local",
                Action = "SystemSettingChanged",
                EntityType = "SystemSetting",
                EntityId = "security.password_policy",
                OldValuesJson = "{\"minLength\":8,\"requireSpecialChar\":false}",
                NewValuesJson = "{\"minLength\":10,\"requireSpecialChar\":true,\"lockoutThreshold\":5}",
                IpAddress = "103.145.72.18",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/131.0.0.0",
                TimestampUtc = now.AddHours(-9),
                CreatedAtUtc = now.AddHours(-9)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = librarianId,
                UserName = "librarian@lms.local",
                Action = "Create",
                EntityType = "Book",
                EntityId = "70000000-0000-0000-0000-000000000001",
                NewValuesJson = "{\"title\":\"Clean Architecture\",\"isbn13\":\"978-0134494166\",\"copiesAdded\":2}",
                IpAddress = "103.145.72.45",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Edg/131.0.0.0",
                TimestampUtc = now.AddDays(-1),
                CreatedAtUtc = now.AddDays(-1)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = null,
                UserName = "unknown@external.net",
                Action = "FailedLogin",
                EntityType = "User",
                EntityId = "auth-attempt-9104",
                NewValuesJson = "{\"reason\":\"InvalidCredentials\",\"attemptCount\":2}",
                IpAddress = "185.220.101.34",
                UserAgent = "Mozilla/5.0 (X11; Linux x86_64) Firefox/132.0",
                TimestampUtc = now.AddDays(-1).AddHours(-3),
                CreatedAtUtc = now.AddDays(-1).AddHours(-3)
            },
            new()
            {
                TenantId = DefaultTenantId,
                UserId = adminUserId,
                UserName = "admin@lms.local",
                Action = "Export",
                EntityType = "Member",
                EntityId = "export-members-202612",
                NewValuesJson = "{\"format\":\"CSV\",\"recordCount\":8,\"scope\":\"DefaultInstitution\"}",
                IpAddress = "103.145.72.18",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/131.0.0.0",
                TimestampUtc = now.AddDays(-2),
                CreatedAtUtc = now.AddDays(-2)
            }
        };

        await context.AuditLogs.AddRangeAsync(logs);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAnalyticsOperationalHistoryAsync(LmsDbContext context, ILogger? logger)
    {
        if (await context.Loans.IgnoreQueryFilters().AnyAsync(l => l.Notes == "[SEED-ANALYTICS]"))
        {
            return;
        }

        logger?.LogInformation("Seeding operational history for Library Intelligence & Analytics...");
        var now = DateTime.UtcNow;

        // 1. Additional Branches
        var sciBranchId = Guid.Parse("40000000-0000-0000-0000-000000000013");
        var medBranchId = Guid.Parse("40000000-0000-0000-0000-000000000014");

        var extraBranches = new[]
        {
            new Branch(sciBranchId, DefaultTenantId)
            {
                InstitutionId = DefaultInstitutionId,
                LibraryId = DefaultLibraryId,
                Code = "BR-SCI",
                Name = "Science & Engineering Annex",
                Address = "100 University Ave, Science Complex",
                Email = "scibranch@cmu.edu",
                PhoneNumber = "+880 1711-000201",
                IsMainBranch = false,
                Status = "Active",
                IsActive = true,
                CreatedAtUtc = now.AddMonths(-5)
            },
            new Branch(medBranchId, DefaultTenantId)
            {
                InstitutionId = DefaultInstitutionId,
                LibraryId = DefaultLibraryId,
                Code = "BR-MED",
                Name = "Medical & Research Wing",
                Address = "100 University Ave, Medical Block",
                Email = "medbranch@cmu.edu",
                PhoneNumber = "+880 1711-000202",
                IsMainBranch = false,
                Status = "Active",
                IsActive = true,
                CreatedAtUtc = now.AddMonths(-4)
            }
        };

        foreach (var b in extraBranches)
        {
            if (!await context.Branches.IgnoreQueryFilters().AnyAsync(x => x.Id == b.Id || x.Code == b.Code))
            {
                await context.Branches.AddAsync(b);
            }
        }
        await context.SaveChangesAsync();

        var existingBranches = await context.Branches.IgnoreQueryFilters()
            .Where(b => b.TenantId == DefaultTenantId)
            .ToListAsync();
        var mainBranch = existingBranches.FirstOrDefault(b => b.Id == DefaultBranchId) ?? existingBranches.First();
        var sciBranch = existingBranches.FirstOrDefault(b => b.Id == sciBranchId) ?? mainBranch;
        var medBranch = existingBranches.FirstOrDefault(b => b.Id == medBranchId) ?? mainBranch;

        // 2. Additional Authors & Publishers
        var authorHumayun = new Author(Guid.Parse("50000000-0000-0000-0000-000000000011"), DefaultTenantId)
        {
            FullName = "Humayun Ahmed",
            Nationality = "Bangladeshi",
            BirthYear = 1948,
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-5)
        };
        var authorKleppmann = new Author(Guid.Parse("50000000-0000-0000-0000-000000000012"), DefaultTenantId)
        {
            FullName = "Martin Kleppmann",
            Nationality = "German",
            BirthYear = 1982,
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-4)
        };
        var authorCormen = new Author(Guid.Parse("50000000-0000-0000-0000-000000000013"), DefaultTenantId)
        {
            FullName = "Thomas H. Cormen",
            Nationality = "American",
            BirthYear = 1956,
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-4)
        };
        var authorBrealey = new Author(Guid.Parse("50000000-0000-0000-0000-000000000014"), DefaultTenantId)
        {
            FullName = "Richard A. Brealey",
            Nationality = "British",
            BirthYear = 1936,
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-3)
        };
        var authorDavidson = new Author(Guid.Parse("50000000-0000-0000-0000-000000000015"), DefaultTenantId)
        {
            FullName = "Stanley Davidson",
            Nationality = "Scottish",
            BirthYear = 1894,
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-2)
        };

        foreach (var a in new[] { authorHumayun, authorKleppmann, authorCormen, authorBrealey, authorDavidson })
        {
            if (!await context.Authors.IgnoreQueryFilters().AnyAsync(x => x.Id == a.Id))
            {
                await context.Authors.AddAsync(a);
            }
        }

        var pubOreilly = new Publisher(Guid.Parse("60000000-0000-0000-0000-000000000011"), DefaultTenantId)
        {
            Name = "O'Reilly Media",
            Code = "PUB-OR",
            Country = "United States",
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-5)
        };
        var pubProthoma = new Publisher(Guid.Parse("60000000-0000-0000-0000-000000000012"), DefaultTenantId)
        {
            Name = "Prothoma Prokashan",
            Code = "PUB-PR",
            Address = "Karwan Bazar, Dhaka",
            Country = "Bangladesh",
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-4)
        };
        var pubMit = new Publisher(Guid.Parse("60000000-0000-0000-0000-000000000013"), DefaultTenantId)
        {
            Name = "MIT Press",
            Code = "PUB-MIT",
            Country = "United States",
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-3)
        };
        var pubElsevier = new Publisher(Guid.Parse("60000000-0000-0000-0000-000000000014"), DefaultTenantId)
        {
            Name = "Elsevier Health",
            Code = "PUB-EL",
            Country = "United Kingdom",
            Status = "Active",
            CreatedAtUtc = now.AddMonths(-2)
        };

        foreach (var p in new[] { pubOreilly, pubProthoma, pubMit, pubElsevier })
        {
            if (!await context.Publishers.IgnoreQueryFilters().AnyAsync(x => x.Id == p.Id))
            {
                await context.Publishers.AddAsync(p);
            }
        }
        await context.SaveChangesAsync();

        var catMap = await context.Categories.IgnoreQueryFilters()
            .Where(c => c.TenantId == DefaultTenantId)
            .ToDictionaryAsync(c => c.Code, c => c.Id);

        Guid? CatId(string code) => catMap.TryGetValue(code, out var id) ? id : null;

        // 3. Additional Books across Categories, Languages & Editions over last 6 months
        var extraBooks = new[]
        {
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000011"), Title: "Designing Data-Intensive Applications", Sub: "Big Ideas Behind Reliable Systems", Isbn: "978-1449373320", Year: 2017, Pages: 616, Lang: "English", Ed: "Hardcover", Cat: "CS", Pub: pubOreilly.Id, Auth: authorKleppmann.Id, MonthsAgo: 5, Price: 1650m, Branch: sciBranch.Id, CopyCount: 4),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000012"), Title: "Introduction to Algorithms (CLRS)", Sub: "4th Comprehensive Edition", Isbn: "978-0262046305", Year: 2022, Pages: 1312, Lang: "English", Ed: "Hardcover", Cat: "CS", Pub: pubMit.Id, Auth: authorCormen.Id, MonthsAgo: 4, Price: 2200m, Branch: sciBranch.Id, CopyCount: 4),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000013"), Title: "Principles of Corporate Finance", Sub: "Global Edition", Isbn: "978-1260565553", Year: 2020, Pages: 960, Lang: "English", Ed: "Hardcover", Cat: "BUS", Pub: pubMit.Id, Auth: authorBrealey.Id, MonthsAgo: 3, Price: 1450m, Branch: mainBranch.Id, CopyCount: 3),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000014"), Title: "Davidson's Principles & Practice of Medicine", Sub: "24th International Edition", Isbn: "978-0702083471", Year: 2023, Pages: 1440, Lang: "English", Ed: "Reference", Cat: "MED", Pub: pubElsevier.Id, Auth: authorDavidson.Id, MonthsAgo: 2, Price: 2800m, Branch: medBranch.Id, CopyCount: 3),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000015"), Title: "Josna o Jononir Golpo", Sub: "Historical Novel of 1971", Isbn: "978-9849000011", Year: 2004, Pages: 528, Lang: "Bengali", Ed: "Paperback", Cat: "LIT", Pub: pubProthoma.Id, Auth: authorHumayun.Id, MonthsAgo: 2, Price: 650m, Branch: mainBranch.Id, CopyCount: 4),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000016"), Title: "Maddhanhya", Sub: "Classical Bengali Epic", Isbn: "978-9849000028", Year: 2007, Pages: 460, Lang: "Bengali", Ed: "Hardcover", Cat: "HIST", Pub: pubProthoma.Id, Auth: authorHumayun.Id, MonthsAgo: 1, Price: 750m, Branch: mainBranch.Id, CopyCount: 3),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000017"), Title: "Applied Engineering Mechanics", Sub: "Statics & Dynamics", Isbn: "978-0134814971", Year: 2021, Pages: 720, Lang: "English", Ed: "Paperback", Cat: "ENG", Pub: pubMit.Id, Auth: authorCormen.Id, MonthsAgo: 1, Price: 1150m, Branch: sciBranch.Id, CopyCount: 3),
            (Id: Guid.Parse("70000000-0000-0000-0000-000000000018"), Title: "Biochemistry & Molecular Biology", Sub: "Laboratory Reference Manual", Isbn: "978-0702081002", Year: 2022, Pages: 640, Lang: "English", Ed: "Reference", Cat: "SCI", Pub: pubElsevier.Id, Auth: authorDavidson.Id, MonthsAgo: 0, Price: 1750m, Branch: medBranch.Id, CopyCount: 2)
        };

        var copyCounter = 101;
        var seededCopies = new List<BookCopy>();

        foreach (var b in extraBooks)
        {
            if (!await context.Books.IgnoreQueryFilters().AnyAsync(x => x.Id == b.Id))
            {
                var createdAt = now.AddMonths(-b.MonthsAgo).AddDays(-5);
                var book = new Book(b.Id, DefaultTenantId)
                {
                    Title = b.Title,
                    Subtitle = b.Sub,
                    ISBN13 = b.Isbn,
                    PublicationYear = b.Year,
                    PageCount = b.Pages,
                    Language = b.Lang,
                    Edition = b.Ed,
                    Description = $"{b.Title} - {b.Sub}",
                    PublisherId = b.Pub,
                    CategoryId = CatId(b.Cat),
                    Status = "Active",
                    IsActive = true,
                    CreatedAtUtc = createdAt
                };
                await context.Books.AddAsync(book);
                await context.BookAuthors.AddAsync(new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = b.Auth,
                    OrderIndex = 1,
                    Role = "Primary"
                });

                for (var c = 0; c < b.CopyCount; c++)
                {
                    var condition = (copyCounter % 7 == 0) ? "Fair" : (copyCounter % 3 == 0 ? "New" : "Good");
                    var copy = new BookCopy(Guid.NewGuid(), DefaultTenantId)
                    {
                        BookId = book.Id,
                        BranchId = b.Branch,
                        AccessionNumber = $"ACC-{copyCounter:D5}",
                        Barcode = $"BC{copyCounter:D6}",
                        Status = "Available",
                        Condition = condition,
                        Price = b.Price,
                        AcquisitionDate = createdAt,
                        AcquisitionSource = "Procurement PO",
                        IsActive = true,
                        CreatedAtUtc = createdAt
                    };
                    await context.BookCopies.AddAsync(copy);
                    seededCopies.Add(copy);
                    copyCounter++;
                }
            }
        }
        await context.SaveChangesAsync();

        if (!seededCopies.Any())
        {
            seededCopies = await context.BookCopies.IgnoreQueryFilters()
                .Where(c => c.TenantId == DefaultTenantId)
                .ToListAsync();
        }

        // 4. Additional Members for varied status/expiry/branch distribution
        var stdType = await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Code == "STANDARD");
        var stuType = await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Code == "STUDENT") ?? stdType;
        var facType = await context.MembershipTypes.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Code == "FACULTY") ?? stdType;

        if (stdType != null)
        {
            var extraMembers = new[]
            {
                (Id: Guid.Parse("40000000-0000-0000-0000-000000000021"), FName: "Farhana", LName: "Karim", Email: "farhana.karim@cmu.edu", Num: "MEM-BD-2001", Cat: "Student", Status: "Active", TypeId: stuType!.Id, BranchId: sciBranch.Id, StartMonthsAgo: 5, ExpDays: 18),
                (Id: Guid.Parse("40000000-0000-0000-0000-000000000022"), FName: "Mahmudul", LName: "Hasan", Email: "mahmud.hasan@cmu.edu", Num: "MEM-BD-2002", Cat: "Faculty", Status: "Active", TypeId: facType!.Id, BranchId: medBranch.Id, StartMonthsAgo: 4, ExpDays: 240),
                (Id: Guid.Parse("40000000-0000-0000-0000-000000000023"), FName: "Nabil", LName: "Rahman", Email: "nabil.rahman@cmu.edu", Num: "MEM-BD-2003", Cat: "Public", Status: "Suspended", TypeId: stdType.Id, BranchId: mainBranch.Id, StartMonthsAgo: 3, ExpDays: 90),
                (Id: Guid.Parse("40000000-0000-0000-0000-000000000024"), FName: "Tasnim", LName: "Tabassum", Email: "tasnim.tabassum@cmu.edu", Num: "MEM-BD-2004", Cat: "Student", Status: "Active", TypeId: stuType.Id, BranchId: sciBranch.Id, StartMonthsAgo: 1, ExpDays: 12)
            };

            foreach (var m in extraMembers)
            {
                if (!await context.Members.IgnoreQueryFilters().AnyAsync(x => x.Id == m.Id || x.Email == m.Email))
                {
                    var mem = new Member(m.Id, DefaultTenantId)
                    {
                        InstitutionId = DefaultInstitutionId,
                        BranchId = m.BranchId,
                        MembershipTypeId = m.TypeId,
                        MembershipNumber = m.Num,
                        FirstName = m.FName,
                        LastName = m.LName,
                        Email = m.Email,
                        PhoneNumber = "+880 1700-112233",
                        Address = "Dhaka, Bangladesh",
                        MemberCategory = m.Cat,
                        Status = m.Status,
                        MembershipStartDate = now.AddMonths(-m.StartMonthsAgo),
                        MembershipExpiryDate = now.AddDays(m.ExpDays),
                        CreatedAtUtc = now.AddMonths(-m.StartMonthsAgo)
                    };
                    await context.Members.AddAsync(mem);
                    await context.LibraryCards.AddAsync(new LibraryCard(DefaultTenantId)
                    {
                        MemberId = mem.Id,
                        CardNumber = $"CARD-{m.Num}",
                        Barcode = $"BC-{m.Num}",
                        Status = m.Status == "Active" ? "Active" : "Suspended",
                        IssueDate = now.AddMonths(-m.StartMonthsAgo),
                        ExpiryDate = now.AddDays(m.ExpDays)
                    });
                }
            }
            await context.SaveChangesAsync();
        }

        var allMembers = await context.Members.IgnoreQueryFilters()
            .Where(m => m.TenantId == DefaultTenantId)
            .ToListAsync();
        var allCopies = await context.BookCopies.IgnoreQueryFilters()
            .Where(c => c.TenantId == DefaultTenantId)
            .ToListAsync();

        if (!allMembers.Any() || !allCopies.Any())
        {
            return;
        }

        // 5. Realistic Historical & Active Loans across the last 90 days
        var availablePool = allCopies.Where(c => c.Status == "Available").ToList();
        var seededLoans = new List<LMS.BuildingBlocks.Domain.Entities.Circulation.Loan>();

        // Schedule: (daysAgo, loanDurationDays, isReturned, isOverdueNow, renewalCount)
        var loanSchedules = new[]
        {
            (75, 11, true, false, 0),
            (68, 13, true, false, 1),
            (60, 18, true, false, 0),
            (52, 9, true, false, 0),
            (45, 14, true, false, 1),
            (38, 10, true, false, 0),
            (28, 12, true, false, 0),
            (26, 8, true, false, 0),
            (24, 16, true, false, 1),
            (22, 11, true, false, 0),
            (20, 7, true, false, 0),
            (18, 13, true, false, 1),
            (16, 10, true, false, 0),
            (14, 9, true, false, 0),
            (12, 8, true, false, 0),
            (10, 6, true, false, 0),
            (8, 5, true, false, 0),
            (23, 0, false, true, 0),
            (19, 0, false, true, 1),
            (7, 0, false, false, 0),
            (5, 0, false, false, 1),
            (4, 0, false, false, 0),
            (2, 0, false, false, 0),
            (1, 0, false, false, 0)
        };

        for (var i = 0; i < loanSchedules.Length; i++)
        {
            var (daysAgo, duration, isReturned, isOverdue, renewals) = loanSchedules[i];
            var copy = availablePool[i % availablePool.Count];
            var member = allMembers[i % allMembers.Count];
            var loanDate = now.AddDays(-daysAgo);
            var dueDate = loanDate.AddDays(14);
            DateTime? returnDate = isReturned ? loanDate.AddDays(duration) : null;
            var status = isReturned ? "Returned" : (isOverdue ? "Overdue" : "Active");

            var loan = new LMS.BuildingBlocks.Domain.Entities.Circulation.Loan(DefaultTenantId)
            {
                BookCopyId = copy.Id,
                MemberId = member.Id,
                BranchId = copy.BranchId,
                LoanDateUtc = loanDate,
                DueDateUtc = dueDate,
                ReturnDateUtc = returnDate,
                RenewalCount = renewals,
                Status = status,
                IssuedBy = "Sarah Jenkins",
                ReceivedBy = isReturned ? "Sarah Jenkins" : null,
                Notes = "[SEED-ANALYTICS]",
                CreatedAtUtc = loanDate
            };
            seededLoans.Add(loan);
            await context.Loans.AddAsync(loan);

            if (!isReturned && i < availablePool.Count)
            {
                copy.Status = "Issued";
                member.TotalActiveLoans += 1;
                if (isOverdue)
                {
                    member.OverdueLoansCount += 1;
                }
            }
        }

        // Mark 1 copy Reserved and 1 UnderRepair for realistic Copy Status breakdown
        var unusedCopy1 = availablePool.FirstOrDefault(c => c.Status == "Available");
        if (unusedCopy1 != null) unusedCopy1.Status = "Reserved";
        var unusedCopy2 = availablePool.LastOrDefault(c => c.Status == "Available");
        if (unusedCopy2 != null && unusedCopy2 != unusedCopy1)
        {
            unusedCopy2.Status = "UnderRepair";
            unusedCopy2.Condition = "Damaged";
        }

        await context.SaveChangesAsync();

        // 6. Reservations (Queued, ReadyForPickup, Fulfilled)
        var allBooks = await context.Books.IgnoreQueryFilters()
            .Where(b => b.TenantId == DefaultTenantId)
            .ToListAsync();

        if (allBooks.Count >= 4)
        {
            var reservationSpecs = new[]
            {
                (Book: allBooks[0], Mem: allMembers[0], Status: "Fulfilled", DaysAgo: 20),
                (Book: allBooks[1], Mem: allMembers[1 % allMembers.Count], Status: "Fulfilled", DaysAgo: 15),
                (Book: allBooks[2], Mem: allMembers[2 % allMembers.Count], Status: "ReadyForPickup", DaysAgo: 3),
                (Book: allBooks[3], Mem: allMembers[3 % allMembers.Count], Status: "Queued", DaysAgo: 2),
                (Book: allBooks[allBooks.Count - 1], Mem: allMembers[4 % allMembers.Count], Status: "Queued", DaysAgo: 1)
            };

            foreach (var r in reservationSpecs)
            {
                await context.Reservations.AddAsync(new LMS.BuildingBlocks.Domain.Entities.Reservations.Reservation(DefaultTenantId)
                {
                    BookId = r.Book.Id,
                    MemberId = r.Mem.Id,
                    BranchId = mainBranch.Id,
                    ReservedDateUtc = now.AddDays(-r.DaysAgo),
                    QueuePosition = 1,
                    Status = r.Status,
                    FulfilledAtUtc = r.Status == "Fulfilled" ? now.AddDays(-r.DaysAgo + 2) : null,
                    PickupDeadlineUtc = r.Status == "ReadyForPickup" ? now.AddDays(3) : null,
                    Notes = "[SEED-ANALYTICS]"
                });
            }
        }

        // 7. Financial Ledgers (FineCharges + Payments in BDT across recent months & aging buckets)
        var memberA = allMembers[0];
        var memberB = allMembers[Math.Min(1, allMembers.Count - 1)];
        var memberC = allMembers[Math.Min(2, allMembers.Count - 1)];
        var memberD = allMembers[Math.Min(3, allMembers.Count - 1)];

        var fineSpecs = new[]
        {
            (Mem: memberA, Amount: 150m, Paid: 150m, Waived: 0m, Reason: "Overdue", Status: "Paid", DaysAgo: 70),
            (Mem: memberB, Amount: 450m, Paid: 450m, Waived: 0m, Reason: "Damage", Status: "Paid", DaysAgo: 42),
            (Mem: memberC, Amount: 200m, Paid: 120m, Waived: 80m, Reason: "Overdue", Status: "Paid", DaysAgo: 25),
            (Mem: memberD, Amount: 300m, Paid: 100m, Waived: 0m, Reason: "Damage", Status: "PartiallyPaid", DaysAgo: 18),
            (Mem: memberC, Amount: 250m, Paid: 0m, Waived: 0m, Reason: "Overdue", Status: "Unpaid", DaysAgo: 40),
            (Mem: memberB, Amount: 100m, Paid: 0m, Waived: 0m, Reason: "CardReplacement", Status: "Unpaid", DaysAgo: 10),
            (Mem: memberD, Amount: 180m, Paid: 0m, Waived: 180m, Reason: "Overdue", Status: "Waived", DaysAgo: 8)
        };

        for (var i = 0; i < fineSpecs.Length; i++)
        {
            var f = fineSpecs[i];
            var fineDate = now.AddDays(-f.DaysAgo);
            await context.FineCharges.AddAsync(new LMS.BuildingBlocks.Domain.Entities.Finance.FineCharge(DefaultTenantId)
            {
                MemberId = f.Mem.Id,
                LoanId = seededLoans.ElementAtOrDefault(i)?.Id,
                Amount = f.Amount,
                PaidAmount = f.Paid,
                WaivedAmount = f.Waived,
                Reason = f.Reason,
                Status = f.Status,
                ChargeDateUtc = fineDate,
                Description = $"[SEED-ANALYTICS] {f.Reason} levy",
                CreatedAtUtc = fineDate
            });

            if (f.Status is "Unpaid" or "PartiallyPaid")
            {
                f.Mem.OutstandingFineBalance += (f.Amount - f.Paid - f.Waived);
            }
        }

        var paymentSpecs = new[]
        {
            (Mem: memberA, Amount: 150m, Method: "Cash", DaysAgo: 68, Receipt: "REC-BD-2026-001"),
            (Mem: memberB, Amount: 450m, Method: "Card", DaysAgo: 40, Receipt: "REC-BD-2026-002"),
            (Mem: memberC, Amount: 120m, Method: "Online", DaysAgo: 23, Receipt: "REC-BD-2026-003"),
            (Mem: memberD, Amount: 100m, Method: "Online", DaysAgo: 14, Receipt: "REC-BD-2026-004")
        };

        foreach (var p in paymentSpecs)
        {
            await context.Payments.AddAsync(new LMS.BuildingBlocks.Domain.Entities.Finance.Payment(DefaultTenantId)
            {
                MemberId = p.Mem.Id,
                Amount = p.Amount,
                PaymentMethod = p.Method,
                PaymentDateUtc = now.AddDays(-p.DaysAgo),
                ReceivedBy = "Sarah Jenkins",
                Status = "Completed",
                ReceiptNumber = p.Receipt,
                Notes = "[SEED-ANALYTICS]"
            });
        }

        // 8. Digital Resources & DigitalAccessLogs
        var extraDigital = new[]
        {
            new DigitalResource(Guid.Parse("80000000-0000-0000-0000-000000000011"), DefaultTenantId)
            {
                BranchId = sciBranch.Id,
                InstitutionId = DefaultInstitutionId,
                Title = "Distributed Systems Lecture Compendium",
                AuthorName = "Martin Kleppmann",
                ResourceType = "ResearchPaper",
                Category = "Computer Science",
                FileFormat = "EPUB",
                FileSizeBytes = 4820000,
                StorageKey = "digital/papers/distributed-systems.epub",
                AccessPolicy = "MemberOnly",
                Status = "Published",
                IsActive = true,
                ViewCount = 96,
                DownloadCount = 41,
                PublishedAtUtc = now.AddMonths(-2)
            },
            new DigitalResource(Guid.Parse("80000000-0000-0000-0000-000000000012"), DefaultTenantId)
            {
                BranchId = mainBranch.Id,
                InstitutionId = DefaultInstitutionId,
                Title = "Bangladesh Economic Review Audio Series",
                AuthorName = "CMU Economics Department",
                ResourceType = "Audio",
                Category = "Business & Economics",
                FileFormat = "MP3",
                FileSizeBytes = 32400000,
                StorageKey = "digital/audio/economic-review.mp3",
                AccessPolicy = "Public",
                Status = "Published",
                IsActive = true,
                ViewCount = 74,
                DownloadCount = 29,
                PublishedAtUtc = now.AddMonths(-1)
            }
        };

        foreach (var dr in extraDigital)
        {
            if (!await context.DigitalResources.IgnoreQueryFilters().AnyAsync(x => x.Id == dr.Id))
            {
                await context.DigitalResources.AddAsync(dr);
            }
        }
        await context.SaveChangesAsync();

        var digitalPool = await context.DigitalResources.IgnoreQueryFilters()
            .Where(d => d.TenantId == DefaultTenantId)
            .ToListAsync();

        if (digitalPool.Any())
        {
            var accessPattern = new[] { 90, 82, 65, 58, 44, 38, 29, 25, 21, 18, 15, 11, 8, 6, 4, 2, 1 };
            for (var i = 0; i < accessPattern.Length; i++)
            {
                var action = (i % 3 == 0) ? "Download" : (i % 4 == 0 ? "Stream" : "View");
                await context.DigitalAccessLogs.AddAsync(new DigitalAccessLog(DefaultTenantId)
                {
                    DigitalResourceId = digitalPool[i % digitalPool.Count].Id,
                    MemberId = allMembers[i % allMembers.Count].Id,
                    AccessTimeUtc = now.AddDays(-accessPattern[i]),
                    Action = action,
                    Outcome = "Success",
                    IpAddress = "103.145.72.20"
                });
            }
        }

        // 9. Library Events
        var extraEvents = new[]
        {
            new LibraryEvent(Guid.Parse("80000000-0000-0000-0000-000000000021"), DefaultTenantId)
            {
                BranchId = mainBranch.Id,
                Title = "Academic Citation & Zotero Bootcamp",
                Category = "Seminar",
                EventType = "Hybrid",
                Venue = "Central Research Hall",
                StartDateTimeUtc = now.AddDays(-18),
                EndDateTimeUtc = now.AddDays(-18).AddHours(2),
                MaxCapacity = 80,
                CurrentRegisteredCount = 68,
                CurrentAttendedCount = 59,
                Status = "Completed",
                IsPublic = true
            },
            new LibraryEvent(Guid.Parse("80000000-0000-0000-0000-000000000022"), DefaultTenantId)
            {
                BranchId = sciBranch.Id,
                Title = "Bengali Literature Monthly Book Club",
                Category = "BookClub",
                EventType = "InPerson",
                Venue = "Main Reading Lounge",
                StartDateTimeUtc = now.AddDays(-7),
                EndDateTimeUtc = now.AddDays(-7).AddHours(2),
                MaxCapacity = 40,
                CurrentRegisteredCount = 34,
                CurrentAttendedCount = 29,
                Status = "Completed",
                IsPublic = true
            }
        };

        foreach (var ev in extraEvents)
        {
            if (!await context.LibraryEvents.IgnoreQueryFilters().AnyAsync(x => x.Id == ev.Id))
            {
                await context.LibraryEvents.AddAsync(ev);
            }
        }

        // 10. Vendor, Procurement POs & Stocktake Session
        var vendorId = Guid.Parse("90000000-0000-0000-0000-000000000001");
        if (!await context.Vendors.IgnoreQueryFilters().AnyAsync(v => v.Id == vendorId))
        {
            await context.Vendors.AddAsync(new LMS.BuildingBlocks.Domain.Entities.Procurement.Vendor(vendorId, DefaultTenantId)
            {
                Name = "Dhaka Academic Book Distributors",
                Code = "VND-BD-01",
                ContactPerson = "Kamrul Islam",
                Email = "orders@dhakabooks.com.bd",
                Phone = "+880 1711-556677",
                Address = "Nilkhet Book Market, Dhaka-1205",
                IsActive = true
            });
            await context.SaveChangesAsync();
        }

        if (!await context.PurchaseOrders.IgnoreQueryFilters().AnyAsync(po => po.OrderNumber == "PO-BD-2026-001"))
        {
            await context.PurchaseOrders.AddRangeAsync(
                new LMS.BuildingBlocks.Domain.Entities.Procurement.PurchaseOrder
                {
                    TenantId = DefaultTenantId,
                    VendorId = vendorId,
                    BranchId = sciBranch.Id,
                    OrderNumber = "PO-BD-2026-001",
                    OrderDateUtc = now.AddDays(-22),
                    ExpectedDeliveryDateUtc = now.AddDays(-10),
                    Status = "Completed",
                    TotalAmount = 18500m,
                    ApprovedBy = "Tanvir Ahmed",
                    ApprovedDateUtc = now.AddDays(-21),
                    Notes = "[SEED-ANALYTICS] Computer Science & Engineering batch"
                },
                new LMS.BuildingBlocks.Domain.Entities.Procurement.PurchaseOrder
                {
                    TenantId = DefaultTenantId,
                    VendorId = vendorId,
                    BranchId = medBranch.Id,
                    OrderNumber = "PO-BD-2026-002",
                    OrderDateUtc = now.AddDays(-8),
                    ExpectedDeliveryDateUtc = now.AddDays(5),
                    Status = "Approved",
                    TotalAmount = 12400m,
                    ApprovedBy = "Tanvir Ahmed",
                    ApprovedDateUtc = now.AddDays(-7),
                    Notes = "[SEED-ANALYTICS] Medical reference editions"
                }
            );
        }

        if (!await context.StocktakeSessions.IgnoreQueryFilters().AnyAsync(s => s.Title == "Q4 2026 Inventory Verification"))
        {
            await context.StocktakeSessions.AddAsync(new StocktakeSession(DefaultTenantId)
            {
                BranchId = mainBranch.Id,
                Title = "Q4 2026 Inventory Verification",
                StartedAtUtc = now.AddDays(-15),
                CompletedAtUtc = now.AddDays(-14),
                Status = "Completed",
                ConductedBy = "Sarah Jenkins",
                Notes = "[SEED-ANALYTICS] Full shelf audit completed cleanly"
            });
        }

        await context.SaveChangesAsync();
    }
}
