using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.BuildingBlocks.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class CompleteSystemModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Username",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_ReturnInspections_LoanId",
                schema: "circulation",
                table: "ReturnInspections");

            migrationBuilder.DropIndex(
                name: "IX_Payments_TenantId",
                schema: "finance",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_PaymentAllocations_TenantId",
                schema: "finance",
                table: "PaymentAllocations");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEvents_StartDateTimeUtc",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEvents_TenantId",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropIndex(
                name: "IX_Libraries_TenantId_Code",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropIndex(
                name: "IX_FineCharges_Status",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropIndex(
                name: "IX_FineCharges_TenantId",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropIndex(
                name: "IX_FineAdjustments_TenantId",
                schema: "finance",
                table: "FineAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_EventRegistrations_LibraryEventId_MemberId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_EventRegistrations_TenantId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.EnsureSchema(
                name: "integrations");

            migrationBuilder.RenameColumn(
                name: "MaxAttendees",
                schema: "events",
                table: "LibraryEvents",
                newName: "MaxCapacity");

            migrationBuilder.RenameColumn(
                name: "IsPublished",
                schema: "events",
                table: "LibraryEvents",
                newName: "IsRegistrationRequired");

            migrationBuilder.RenameColumn(
                name: "CurrentAttendees",
                schema: "events",
                table: "LibraryEvents",
                newName: "CurrentRegisteredCount");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "procurement",
                table: "Vendors",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxId",
                schema: "procurement",
                table: "Vendors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                schema: "procurement",
                table: "Vendors",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AccessFailedCount",
                schema: "identity",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "EmailConfirmed",
                schema: "identity",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EmailVerificationToken",
                schema: "identity",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmailVerificationTokenExpiresAtUtc",
                schema: "identity",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LockoutEnabled",
                schema: "identity",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockoutEndUtc",
                schema: "identity",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedEmail",
                schema: "identity",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NormalizedUsername",
                schema: "identity",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PasswordChangedAtUtc",
                schema: "identity",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordResetToken",
                schema: "identity",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PasswordResetTokenExpiresAtUtc",
                schema: "identity",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "catalog",
                table: "Subjects",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "catalog",
                table: "Subjects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "catalog",
                table: "Subjects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "ConductedBy",
                schema: "inventory",
                table: "StocktakeSessions",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "inventory",
                table: "StocktakeSessions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ScannedBy",
                schema: "inventory",
                table: "StocktakeItems",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "inventory",
                table: "StocktakeItems",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "identity",
                table: "Roles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Scope",
                schema: "identity",
                table: "Roles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAtUtc",
                schema: "reservations",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelledBy",
                schema: "reservations",
                table: "Reservations",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FulfilledAtUtc",
                schema: "reservations",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "reservations",
                table: "Reservations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PickupDeadlineUtc",
                schema: "reservations",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AllocatedBy",
                schema: "reservations",
                table: "ReservationHolds",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "reservations",
                table: "ReservationHolds",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByIp",
                schema: "identity",
                table: "RefreshTokens",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RevokedAtUtc",
                schema: "identity",
                table: "RefreshTokens",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevokedReason",
                schema: "identity",
                table: "RefreshTokens",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "identity",
                table: "RefreshTokens",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Author",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BookId",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Isbn",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseOrderId",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewDateUtc",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNotes",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedBy",
                schema: "procurement",
                table: "PurchaseRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                schema: "procurement",
                table: "PurchaseOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                schema: "procurement",
                table: "PurchaseOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDateUtc",
                schema: "procurement",
                table: "PurchaseOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedDeliveryDateUtc",
                schema: "procurement",
                table: "PurchaseOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BookId",
                schema: "procurement",
                table: "PurchaseOrderItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseRequestId",
                schema: "procurement",
                table: "PurchaseOrderItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "catalog",
                table: "Publishers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "catalog",
                table: "Publishers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                schema: "catalog",
                table: "Publishers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "catalog",
                table: "Publishers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "catalog",
                table: "Publishers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "finance",
                table: "Payments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "finance",
                table: "Payments",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialNotes",
                schema: "library",
                table: "OperatingHours",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                schema: "communication",
                table: "NotificationRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NavigationUrl",
                schema: "communication",
                table: "NotificationRecords",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReadAtUtc",
                schema: "communication",
                table: "NotificationRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceId",
                schema: "communication",
                table: "NotificationRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChangedBy",
                schema: "members",
                table: "MemberStatusHistories",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                schema: "membership",
                table: "MembershipTypes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationMonths",
                schema: "membership",
                table: "MembershipTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MembershipFee",
                schema: "membership",
                table: "MembershipTypes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "membership",
                table: "MembershipTypes",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "members",
                table: "Members",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstitutionId",
                schema: "members",
                table: "Members",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberCategory",
                schema: "members",
                table: "Members",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "members",
                table: "Members",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OverdueLoansCount",
                schema: "members",
                table: "Members",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "members",
                table: "Members",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalActiveLoans",
                schema: "members",
                table: "Members",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "circulation",
                table: "Loans",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowWaitlist",
                schema: "events",
                table: "LibraryEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "AllowedMembershipTypeIds",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BannerImageUrl",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentAttendedCount",
                schema: "events",
                table: "LibraryEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EligibilityNotes",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventType",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                schema: "events",
                table: "LibraryEvents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OrganizerName",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationCloseDateUtc",
                schema: "events",
                table: "LibraryEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationOpenDateUtc",
                schema: "events",
                table: "LibraryEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "events",
                table: "LibraryEvents",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Venue",
                schema: "events",
                table: "LibraryEvents",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "members",
                table: "LibraryCards",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "library",
                table: "Libraries",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "library",
                table: "Institutions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StateOrProvince",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Website",
                schema: "library",
                table: "Institutions",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InvoiceAmount",
                schema: "procurement",
                table: "GoodsReceipts",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvoiceDateUtc",
                schema: "procurement",
                table: "GoodsReceipts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                schema: "procurement",
                table: "GoodsReceipts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "finance",
                table: "FineCharges",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "finance",
                table: "FineCharges",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "finance",
                table: "FineCharges",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                schema: "events",
                table: "EventRegistrations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAtUtc",
                schema: "events",
                table: "EventRegistrations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "events",
                table: "EventRegistrations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "events",
                table: "EventRegistrations",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AccessExpiryDateUtc",
                schema: "digital",
                table: "DigitalResources",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccessPolicy",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AllowedMembershipTypeIds",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAtUtc",
                schema: "digital",
                table: "DigitalResources",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AuthorName",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "digital",
                table: "DigitalResources",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DownloadCount",
                schema: "digital",
                table: "DigitalResources",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FileHashSha256",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstitutionId",
                schema: "digital",
                table: "DigitalResources",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDownloadAllowed",
                schema: "digital",
                table: "DigitalResources",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Isbn",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Keywords",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Language",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LibraryId",
                schema: "digital",
                table: "DigitalResources",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxDownloadCount",
                schema: "digital",
                table: "DigitalResources",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PublicationYear",
                schema: "digital",
                table: "DigitalResources",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedAtUtc",
                schema: "digital",
                table: "DigitalResources",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublisherName",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "digital",
                table: "DigitalResources",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subtitle",
                schema: "digital",
                table: "DigitalResources",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UploadedByUserId",
                schema: "digital",
                table: "DigitalResources",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ViewCount",
                schema: "digital",
                table: "DigitalResources",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "MemberId",
                schema: "digital",
                table: "DigitalAccessLogs",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "DenialReason",
                schema: "digital",
                table: "DigitalAccessLogs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Outcome",
                schema: "digital",
                table: "DigitalAccessLogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "digital",
                table: "DigitalAccessLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChangedBy",
                schema: "inventory",
                table: "CopyStatusHistories",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "catalog",
                table: "Classifications",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "catalog",
                table: "Classifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "catalog",
                table: "Classifications",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ParentClassificationId",
                schema: "catalog",
                table: "Classifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "catalog",
                table: "Categories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "catalog",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "library",
                table: "Branches",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstitutionId",
                schema: "library",
                table: "Branches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "library",
                table: "Branches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "library",
                table: "Branches",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "CoverImageUrl",
                schema: "catalog",
                table: "Books",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClassificationId",
                schema: "catalog",
                table: "Books",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "catalog",
                table: "Books",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "catalog",
                table: "Books",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AcquisitionSource",
                schema: "inventory",
                table: "BookCopies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "inventory",
                table: "BookCopies",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "inventory",
                table: "BookCopies",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BirthYear",
                schema: "catalog",
                table: "Authors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeathYear",
                schema: "catalog",
                table: "Authors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "catalog",
                table: "Authors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Website",
                schema: "catalog",
                table: "Authors",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccessionSequences",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    LastNumber = table.Column<long>(type: "bigint", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessionSequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventAttendances",
                schema: "events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LibraryEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventRegistrationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MarkedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AttendanceTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventAttendances_EventRegistrations_EventRegistrationId",
                        column: x => x.EventRegistrationId,
                        principalSchema: "events",
                        principalTable: "EventRegistrations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EventAttendances_LibraryEvents_LibraryEventId",
                        column: x => x.LibraryEventId,
                        principalSchema: "events",
                        principalTable: "LibraryEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventAttendances_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "members",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExportJobs",
                schema: "integrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FileFormat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FilterCriteriaJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SelectedColumnsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StorageKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    TotalRecords = table.Column<int>(type: "int", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExportJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceiptItems",
                schema: "procurement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsReceiptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseOrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceivedQuantity = table.Column<int>(type: "int", nullable: false),
                    RejectedQuantity = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiptItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItems_GoodsReceipts_GoodsReceiptId",
                        column: x => x.GoodsReceiptId,
                        principalSchema: "procurement",
                        principalTable: "GoodsReceipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItems_PurchaseOrderItems_PurchaseOrderItemId",
                        column: x => x.PurchaseOrderItemId,
                        principalSchema: "procurement",
                        principalTable: "PurchaseOrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ImportJobs",
                schema: "integrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    FileFormat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConflictPolicy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalRows = table.Column<int>(type: "int", nullable: false),
                    ValidRows = table.Column<int>(type: "int", nullable: false),
                    InvalidRows = table.Column<int>(type: "int", nullable: false),
                    ProcessedRows = table.Column<int>(type: "int", nullable: false),
                    SuccessfulRows = table.Column<int>(type: "int", nullable: false),
                    FailedRows = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IntegrationConfigurations",
                schema: "integrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IntegrationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    BaseUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ApiKeyMasked = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EncryptedSecret = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HealthStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastHealthCheckUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastExecutionUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastExecutionStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntegrationConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryTransactions",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookCopyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DestinationBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SourceLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DestinationLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PreviousStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PreviousCondition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NewCondition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PerformedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    TransactionDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_BookCopies_BookCopyId",
                        column: x => x.BookCopyId,
                        principalSchema: "inventory",
                        principalTable: "BookCopies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_Branches_DestinationBranchId",
                        column: x => x.DestinationBranchId,
                        principalSchema: "library",
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_Branches_SourceBranchId",
                        column: x => x.SourceBranchId,
                        principalSchema: "library",
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_Locations_DestinationLocationId",
                        column: x => x.DestinationLocationId,
                        principalSchema: "library",
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_Locations_SourceLocationId",
                        column: x => x.SourceLocationId,
                        principalSchema: "library",
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemberSequences",
                schema: "members",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    LastSequence = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberSequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MembershipRenewals",
                schema: "members",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MembershipTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NewExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FeePaid = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProcessedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipRenewals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MembershipRenewals_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "members",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MembershipRenewals_MembershipTypes_MembershipTypeId",
                        column: x => x.MembershipTypeId,
                        principalSchema: "membership",
                        principalTable: "MembershipTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NotificationPreferences",
                schema: "communication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InAppEnabled = table.Column<bool>(type: "bit", nullable: false),
                    EmailEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReadingPrograms",
                schema: "events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TargetGoal = table.Column<int>(type: "int", nullable: false),
                    StartDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EnrolledMembersCount = table.Column<int>(type: "int", nullable: false),
                    CompletedMembersCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingPrograms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReadingPrograms_Branches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "library",
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "UserInvitations",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    AcceptedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InvitedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInvitations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImportRowErrors",
                schema: "integrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImportJobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowNumber = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RawValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportRowErrors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImportRowErrors_ImportJobs_ImportJobId",
                        column: x => x.ImportJobId,
                        principalSchema: "integrations",
                        principalTable: "ImportJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IntegrationExecutionLogs",
                schema: "integrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IntegrationConfigurationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IntegrationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PayloadSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    ResponseStatusCode = table.Column<int>(type: "int", nullable: true),
                    ResponseSummary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DurationMs = table.Column<long>(type: "bigint", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExecutedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntegrationExecutionLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IntegrationExecutionLogs_IntegrationConfigurations_IntegrationConfigurationId",
                        column: x => x.IntegrationConfigurationId,
                        principalSchema: "integrations",
                        principalTable: "IntegrationConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReadingProgramEnrollments",
                schema: "events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReadingProgramId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnrollmentDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrentProgress = table.Column<int>(type: "int", nullable: false),
                    TargetGoal = table.Column<int>(type: "int", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingProgramEnrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReadingProgramEnrollments_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "members",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReadingProgramEnrollments_ReadingPrograms_ReadingProgramId",
                        column: x => x.ReadingProgramId,
                        principalSchema: "events",
                        principalTable: "ReadingPrograms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReadingProgressLogs",
                schema: "events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReadingProgramEnrollmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReadingProgramId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BookTitle = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AuthorName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LogDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProgressUnits = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingProgressLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReadingProgressLogs_Books_BookId",
                        column: x => x.BookId,
                        principalSchema: "catalog",
                        principalTable: "Books",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReadingProgressLogs_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "members",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReadingProgressLogs_ReadingProgramEnrollments_ReadingProgramEnrollmentId",
                        column: x => x.ReadingProgramEnrollmentId,
                        principalSchema: "events",
                        principalTable: "ReadingProgramEnrollments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReadingProgressLogs_ReadingPrograms_ReadingProgramId",
                        column: x => x.ReadingProgramId,
                        principalSchema: "events",
                        principalTable: "ReadingPrograms",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmailVerificationToken",
                schema: "identity",
                table: "Users",
                column: "EmailVerificationToken");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PasswordResetToken",
                schema: "identity",
                table: "Users",
                column: "PasswordResetToken");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId_NormalizedEmail",
                schema: "identity",
                table: "Users",
                columns: new[] { "TenantId", "NormalizedEmail" },
                unique: true,
                filter: "[TenantId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId_NormalizedUsername",
                schema: "identity",
                table: "Users",
                columns: new[] { "TenantId", "NormalizedUsername" },
                unique: true,
                filter: "[TenantId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                schema: "identity",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_TenantId_Code",
                schema: "catalog",
                table: "Subjects",
                columns: new[] { "TenantId", "Code" });

            migrationBuilder.CreateIndex(
                name: "IX_StocktakeItems_ExpectedLocationId",
                schema: "inventory",
                table: "StocktakeItems",
                column: "ExpectedLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StocktakeItems_FoundLocationId",
                schema: "inventory",
                table: "StocktakeItems",
                column: "FoundLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_TenantId",
                schema: "identity",
                table: "Roles",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                schema: "identity",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnInspections_LoanId",
                schema: "circulation",
                table: "ReturnInspections",
                column: "LoanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TenantId_BookId_QueuePosition",
                schema: "reservations",
                table: "Reservations",
                columns: new[] { "TenantId", "BookId", "QueuePosition" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TenantId_BookId_Status",
                schema: "reservations",
                table: "Reservations",
                columns: new[] { "TenantId", "BookId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TenantId_MemberId_Status",
                schema: "reservations",
                table: "Reservations",
                columns: new[] { "TenantId", "MemberId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationHolds_TenantId_BookCopyId_Status",
                schema: "reservations",
                table: "ReservationHolds",
                columns: new[] { "TenantId", "BookCopyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationHolds_TenantId_HoldExpiresAtUtc_Status",
                schema: "reservations",
                table: "ReservationHolds",
                columns: new[] { "TenantId", "HoldExpiresAtUtc", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TenantId",
                schema: "identity",
                table: "RefreshTokens",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_TenantId_Status",
                schema: "procurement",
                table: "PurchaseRequests",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_TenantId_Status",
                schema: "procurement",
                table: "PurchaseOrders",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TenantId_MemberId",
                schema: "finance",
                table: "Payments",
                columns: new[] { "TenantId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAllocations_TenantId_FineChargeId",
                schema: "finance",
                table: "PaymentAllocations",
                columns: new[] { "TenantId", "FineChargeId" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAllocations_TenantId_PaymentId",
                schema: "finance",
                table: "PaymentAllocations",
                columns: new[] { "TenantId", "PaymentId" });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationRecords_IsRead",
                schema: "communication",
                table: "NotificationRecords",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationRecords_UserId_IsRead",
                schema: "communication",
                table: "NotificationRecords",
                columns: new[] { "UserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Members_BranchId",
                schema: "members",
                table: "Members",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_InstitutionId",
                schema: "members",
                table: "Members",
                column: "InstitutionId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_TenantId_BranchId_Code",
                schema: "library",
                table: "Locations",
                columns: new[] { "TenantId", "BranchId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loans_TenantId_BookCopyId_Status",
                schema: "circulation",
                table: "Loans",
                columns: new[] { "TenantId", "BookCopyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Loans_TenantId_MemberId_Status",
                schema: "circulation",
                table: "Loans",
                columns: new[] { "TenantId", "MemberId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Loans_TenantId_Status_DueDateUtc",
                schema: "circulation",
                table: "Loans",
                columns: new[] { "TenantId", "Status", "DueDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEvents_TenantId_BranchId",
                schema: "events",
                table: "LibraryEvents",
                columns: new[] { "TenantId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEvents_TenantId_StartDateTimeUtc",
                schema: "events",
                table: "LibraryEvents",
                columns: new[] { "TenantId", "StartDateTimeUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEvents_TenantId_Status",
                schema: "events",
                table: "LibraryEvents",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Libraries_TenantId_InstitutionId_Code",
                schema: "library",
                table: "Libraries",
                columns: new[] { "TenantId", "InstitutionId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_TenantId_ReceiptNumber",
                schema: "procurement",
                table: "GoodsReceipts",
                columns: new[] { "TenantId", "ReceiptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FineCharges_ChargeDateUtc",
                schema: "finance",
                table: "FineCharges",
                column: "ChargeDateUtc");

            migrationBuilder.CreateIndex(
                name: "IX_FineCharges_TenantId_MemberId_Status",
                schema: "finance",
                table: "FineCharges",
                columns: new[] { "TenantId", "MemberId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_FineCharges_TenantId_Status",
                schema: "finance",
                table: "FineCharges",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_FineAdjustments_TenantId_FineChargeId",
                schema: "finance",
                table: "FineAdjustments",
                columns: new[] { "TenantId", "FineChargeId" });

            migrationBuilder.CreateIndex(
                name: "IX_EventRegistrations_LibraryEventId",
                schema: "events",
                table: "EventRegistrations",
                column: "LibraryEventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventRegistrations_TenantId_LibraryEventId_MemberId",
                schema: "events",
                table: "EventRegistrations",
                columns: new[] { "TenantId", "LibraryEventId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_EventRegistrations_TenantId_MemberId",
                schema: "events",
                table: "EventRegistrations",
                columns: new[] { "TenantId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_EventRegistrations_TenantId_Status",
                schema: "events",
                table: "EventRegistrations",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DigitalResources_AccessPolicy",
                schema: "digital",
                table: "DigitalResources",
                column: "AccessPolicy");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalResources_Category",
                schema: "digital",
                table: "DigitalResources",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalResources_Status",
                schema: "digital",
                table: "DigitalResources",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalAccessLogs_Action",
                schema: "digital",
                table: "DigitalAccessLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalAccessLogs_Outcome",
                schema: "digital",
                table: "DigitalAccessLogs",
                column: "Outcome");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalAccessLogs_UserId",
                schema: "digital",
                table: "DigitalAccessLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Classifications_ParentClassificationId",
                schema: "catalog",
                table: "Classifications",
                column: "ParentClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_InstitutionId",
                schema: "library",
                table: "Branches",
                column: "InstitutionId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_ClassificationId",
                schema: "catalog",
                table: "Books",
                column: "ClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_TenantId_ISBN10",
                schema: "catalog",
                table: "Books",
                columns: new[] { "TenantId", "ISBN10" });

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthors_BookId",
                schema: "catalog",
                table: "BookAuthors",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessionSequences_TenantId",
                schema: "inventory",
                table: "AccessionSequences",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessionSequences_TenantId_Prefix_Year",
                schema: "inventory",
                table: "AccessionSequences",
                columns: new[] { "TenantId", "Prefix", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_EventRegistrationId",
                schema: "events",
                table: "EventAttendances",
                column: "EventRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_LibraryEventId",
                schema: "events",
                table: "EventAttendances",
                column: "LibraryEventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_MemberId",
                schema: "events",
                table: "EventAttendances",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_TenantId_LibraryEventId",
                schema: "events",
                table: "EventAttendances",
                columns: new[] { "TenantId", "LibraryEventId" });

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_TenantId_MemberId",
                schema: "events",
                table: "EventAttendances",
                columns: new[] { "TenantId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_ExportJobs_TenantId_EntityType",
                schema: "integrations",
                table: "ExportJobs",
                columns: new[] { "TenantId", "EntityType" });

            migrationBuilder.CreateIndex(
                name: "IX_ExportJobs_TenantId_ExpiresAtUtc",
                schema: "integrations",
                table: "ExportJobs",
                columns: new[] { "TenantId", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ExportJobs_TenantId_Status",
                schema: "integrations",
                table: "ExportJobs",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItems_GoodsReceiptId",
                schema: "procurement",
                table: "GoodsReceiptItems",
                column: "GoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItems_PurchaseOrderItemId",
                schema: "procurement",
                table: "GoodsReceiptItems",
                column: "PurchaseOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItems_TenantId",
                schema: "procurement",
                table: "GoodsReceiptItems",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportJobs_TenantId_CreatedAtUtc",
                schema: "integrations",
                table: "ImportJobs",
                columns: new[] { "TenantId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ImportJobs_TenantId_EntityType",
                schema: "integrations",
                table: "ImportJobs",
                columns: new[] { "TenantId", "EntityType" });

            migrationBuilder.CreateIndex(
                name: "IX_ImportJobs_TenantId_Status",
                schema: "integrations",
                table: "ImportJobs",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ImportRowErrors_ImportJobId",
                schema: "integrations",
                table: "ImportRowErrors",
                column: "ImportJobId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportRowErrors_RowNumber",
                schema: "integrations",
                table: "ImportRowErrors",
                column: "RowNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ImportRowErrors_TenantId_ImportJobId",
                schema: "integrations",
                table: "ImportRowErrors",
                columns: new[] { "TenantId", "ImportJobId" });

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationConfigurations_TenantId_IntegrationType",
                schema: "integrations",
                table: "IntegrationConfigurations",
                columns: new[] { "TenantId", "IntegrationType" });

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationConfigurations_TenantId_IsEnabled",
                schema: "integrations",
                table: "IntegrationConfigurations",
                columns: new[] { "TenantId", "IsEnabled" });

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationExecutionLogs_IntegrationConfigurationId",
                schema: "integrations",
                table: "IntegrationExecutionLogs",
                column: "IntegrationConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationExecutionLogs_TenantId_ExecutedAtUtc",
                schema: "integrations",
                table: "IntegrationExecutionLogs",
                columns: new[] { "TenantId", "ExecutedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationExecutionLogs_TenantId_IntegrationConfigurationId",
                schema: "integrations",
                table: "IntegrationExecutionLogs",
                columns: new[] { "TenantId", "IntegrationConfigurationId" });

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationExecutionLogs_TenantId_IsSuccess",
                schema: "integrations",
                table: "IntegrationExecutionLogs",
                columns: new[] { "TenantId", "IsSuccess" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_BookCopyId",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "BookCopyId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_DestinationBranchId",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "DestinationBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_DestinationLocationId",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "DestinationLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_SourceBranchId",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "SourceBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_SourceLocationId",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "SourceLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_TenantId",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_TransactionDateUtc",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "TransactionDateUtc");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_TransactionType",
                schema: "inventory",
                table: "InventoryTransactions",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_MemberSequences_TenantId",
                schema: "members",
                table: "MemberSequences",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberSequences_TenantId_Prefix_Year",
                schema: "members",
                table: "MemberSequences",
                columns: new[] { "TenantId", "Prefix", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MembershipRenewals_MemberId",
                schema: "members",
                table: "MembershipRenewals",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipRenewals_MembershipTypeId",
                schema: "members",
                table: "MembershipRenewals",
                column: "MembershipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipRenewals_TenantId",
                schema: "members",
                table: "MembershipRenewals",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreferences_TenantId",
                schema: "communication",
                table: "NotificationPreferences",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreferences_TenantId_UserId_Category",
                schema: "communication",
                table: "NotificationPreferences",
                columns: new[] { "TenantId", "UserId", "Category" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreferences_UserId",
                schema: "communication",
                table: "NotificationPreferences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgramEnrollments_MemberId",
                schema: "events",
                table: "ReadingProgramEnrollments",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgramEnrollments_ReadingProgramId",
                schema: "events",
                table: "ReadingProgramEnrollments",
                column: "ReadingProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgramEnrollments_TenantId_MemberId",
                schema: "events",
                table: "ReadingProgramEnrollments",
                columns: new[] { "TenantId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgramEnrollments_TenantId_ReadingProgramId_MemberId",
                schema: "events",
                table: "ReadingProgramEnrollments",
                columns: new[] { "TenantId", "ReadingProgramId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReadingPrograms_BranchId",
                schema: "events",
                table: "ReadingPrograms",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingPrograms_TenantId_StartDateUtc_EndDateUtc",
                schema: "events",
                table: "ReadingPrograms",
                columns: new[] { "TenantId", "StartDateUtc", "EndDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ReadingPrograms_TenantId_Status",
                schema: "events",
                table: "ReadingPrograms",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgressLogs_BookId",
                schema: "events",
                table: "ReadingProgressLogs",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgressLogs_MemberId",
                schema: "events",
                table: "ReadingProgressLogs",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgressLogs_ReadingProgramEnrollmentId",
                schema: "events",
                table: "ReadingProgressLogs",
                column: "ReadingProgramEnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgressLogs_ReadingProgramId",
                schema: "events",
                table: "ReadingProgressLogs",
                column: "ReadingProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgressLogs_TenantId_MemberId",
                schema: "events",
                table: "ReadingProgressLogs",
                columns: new[] { "TenantId", "MemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReadingProgressLogs_TenantId_ReadingProgramEnrollmentId",
                schema: "events",
                table: "ReadingProgressLogs",
                columns: new[] { "TenantId", "ReadingProgramEnrollmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_UserInvitations_TenantId",
                schema: "identity",
                table: "UserInvitations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_UserInvitations_TenantId_NormalizedEmail",
                schema: "identity",
                table: "UserInvitations",
                columns: new[] { "TenantId", "NormalizedEmail" });

            migrationBuilder.CreateIndex(
                name: "IX_UserInvitations_Token",
                schema: "identity",
                table: "UserInvitations",
                column: "Token",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Authors_AuthorId",
                schema: "catalog",
                table: "BookAuthors",
                column: "AuthorId",
                principalSchema: "catalog",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Books_BookId",
                schema: "catalog",
                table: "BookAuthors",
                column: "BookId",
                principalSchema: "catalog",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookCopies_Books_BookId",
                schema: "inventory",
                table: "BookCopies",
                column: "BookId",
                principalSchema: "catalog",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BookCopies_Branches_BranchId",
                schema: "inventory",
                table: "BookCopies",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BookCopies_Locations_LocationId",
                schema: "inventory",
                table: "BookCopies",
                column: "LocationId",
                principalSchema: "library",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Categories_CategoryId",
                schema: "catalog",
                table: "Books",
                column: "CategoryId",
                principalSchema: "catalog",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Classifications_ClassificationId",
                schema: "catalog",
                table: "Books",
                column: "ClassificationId",
                principalSchema: "catalog",
                principalTable: "Classifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Publishers_PublisherId",
                schema: "catalog",
                table: "Books",
                column: "PublisherId",
                principalSchema: "catalog",
                principalTable: "Publishers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowingPolicies_MembershipTypes_MembershipTypeId",
                schema: "membership",
                table: "BorrowingPolicies",
                column: "MembershipTypeId",
                principalSchema: "membership",
                principalTable: "MembershipTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_Institutions_InstitutionId",
                schema: "library",
                table: "Branches",
                column: "InstitutionId",
                principalSchema: "library",
                principalTable: "Institutions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_Libraries_LibraryId",
                schema: "library",
                table: "Branches",
                column: "LibraryId",
                principalSchema: "library",
                principalTable: "Libraries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Categories_ParentCategoryId",
                schema: "catalog",
                table: "Categories",
                column: "ParentCategoryId",
                principalSchema: "catalog",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Classifications_Classifications_ParentClassificationId",
                schema: "catalog",
                table: "Classifications",
                column: "ParentClassificationId",
                principalSchema: "catalog",
                principalTable: "Classifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CopyStatusHistories_BookCopies_BookCopyId",
                schema: "inventory",
                table: "CopyStatusHistories",
                column: "BookCopyId",
                principalSchema: "inventory",
                principalTable: "BookCopies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventRegistrations_LibraryEvents_LibraryEventId",
                schema: "events",
                table: "EventRegistrations",
                column: "LibraryEventId",
                principalSchema: "events",
                principalTable: "LibraryEvents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventRegistrations_Members_MemberId",
                schema: "events",
                table: "EventRegistrations",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FineAdjustments_FineCharges_FineChargeId",
                schema: "finance",
                table: "FineAdjustments",
                column: "FineChargeId",
                principalSchema: "finance",
                principalTable: "FineCharges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FineCharges_Loans_LoanId",
                schema: "finance",
                table: "FineCharges",
                column: "LoanId",
                principalSchema: "circulation",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_FineCharges_Members_MemberId",
                schema: "finance",
                table: "FineCharges",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceipts_PurchaseOrders_PurchaseOrderId",
                schema: "procurement",
                table: "GoodsReceipts",
                column: "PurchaseOrderId",
                principalSchema: "procurement",
                principalTable: "PurchaseOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Libraries_Institutions_InstitutionId",
                schema: "library",
                table: "Libraries",
                column: "InstitutionId",
                principalSchema: "library",
                principalTable: "Institutions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LibraryCards_Members_MemberId",
                schema: "members",
                table: "LibraryCards",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LibraryEvents_Branches_BranchId",
                schema: "events",
                table: "LibraryEvents",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanRenewals_Loans_LoanId",
                schema: "circulation",
                table: "LoanRenewals",
                column: "LoanId",
                principalSchema: "circulation",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_BookCopies_BookCopyId",
                schema: "circulation",
                table: "Loans",
                column: "BookCopyId",
                principalSchema: "inventory",
                principalTable: "BookCopies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Branches_BranchId",
                schema: "circulation",
                table: "Loans",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Members_MemberId",
                schema: "circulation",
                table: "Loans",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Branches_BranchId",
                schema: "library",
                table: "Locations",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Branches_BranchId",
                schema: "members",
                table: "Members",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Institutions_InstitutionId",
                schema: "members",
                table: "Members",
                column: "InstitutionId",
                principalSchema: "library",
                principalTable: "Institutions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_MembershipTypes_MembershipTypeId",
                schema: "members",
                table: "Members",
                column: "MembershipTypeId",
                principalSchema: "membership",
                principalTable: "MembershipTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Users_UserId",
                schema: "members",
                table: "Members",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberStatusHistories_Members_MemberId",
                schema: "members",
                table: "MemberStatusHistories",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OperatingHours_Branches_BranchId",
                schema: "library",
                table: "OperatingHours",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentAllocations_FineCharges_FineChargeId",
                schema: "finance",
                table: "PaymentAllocations",
                column: "FineChargeId",
                principalSchema: "finance",
                principalTable: "FineCharges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentAllocations_Payments_PaymentId",
                schema: "finance",
                table: "PaymentAllocations",
                column: "PaymentId",
                principalSchema: "finance",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Members_MemberId",
                schema: "finance",
                table: "Payments",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderItems_PurchaseOrders_PurchaseOrderId",
                schema: "procurement",
                table: "PurchaseOrderItems",
                column: "PurchaseOrderId",
                principalSchema: "procurement",
                principalTable: "PurchaseOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Vendors_VendorId",
                schema: "procurement",
                table: "PurchaseOrders",
                column: "VendorId",
                principalSchema: "procurement",
                principalTable: "Vendors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationHolds_BookCopies_BookCopyId",
                schema: "reservations",
                table: "ReservationHolds",
                column: "BookCopyId",
                principalSchema: "inventory",
                principalTable: "BookCopies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationHolds_Reservations_ReservationId",
                schema: "reservations",
                table: "ReservationHolds",
                column: "ReservationId",
                principalSchema: "reservations",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Books_BookId",
                schema: "reservations",
                table: "Reservations",
                column: "BookId",
                principalSchema: "catalog",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Branches_BranchId",
                schema: "reservations",
                table: "Reservations",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Members_MemberId",
                schema: "reservations",
                table: "Reservations",
                column: "MemberId",
                principalSchema: "members",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnInspections_BookCopies_BookCopyId",
                schema: "circulation",
                table: "ReturnInspections",
                column: "BookCopyId",
                principalSchema: "inventory",
                principalTable: "BookCopies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnInspections_Loans_LoanId",
                schema: "circulation",
                table: "ReturnInspections",
                column: "LoanId",
                principalSchema: "circulation",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                schema: "identity",
                table: "RolePermissions",
                column: "PermissionId",
                principalSchema: "identity",
                principalTable: "Permissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Roles_RoleId",
                schema: "identity",
                table: "RolePermissions",
                column: "RoleId",
                principalSchema: "identity",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StocktakeItems_BookCopies_BookCopyId",
                schema: "inventory",
                table: "StocktakeItems",
                column: "BookCopyId",
                principalSchema: "inventory",
                principalTable: "BookCopies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StocktakeItems_Locations_ExpectedLocationId",
                schema: "inventory",
                table: "StocktakeItems",
                column: "ExpectedLocationId",
                principalSchema: "library",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StocktakeItems_Locations_FoundLocationId",
                schema: "inventory",
                table: "StocktakeItems",
                column: "FoundLocationId",
                principalSchema: "library",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StocktakeItems_StocktakeSessions_StocktakeSessionId",
                schema: "inventory",
                table: "StocktakeItems",
                column: "StocktakeSessionId",
                principalSchema: "inventory",
                principalTable: "StocktakeSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StocktakeSessions_Branches_BranchId",
                schema: "inventory",
                table: "StocktakeSessions",
                column: "BranchId",
                principalSchema: "library",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                schema: "identity",
                table: "UserRoles",
                column: "RoleId",
                principalSchema: "identity",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Users_UserId",
                schema: "identity",
                table: "UserRoles",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Authors_AuthorId",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Books_BookId",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropForeignKey(
                name: "FK_BookCopies_Books_BookId",
                schema: "inventory",
                table: "BookCopies");

            migrationBuilder.DropForeignKey(
                name: "FK_BookCopies_Branches_BranchId",
                schema: "inventory",
                table: "BookCopies");

            migrationBuilder.DropForeignKey(
                name: "FK_BookCopies_Locations_LocationId",
                schema: "inventory",
                table: "BookCopies");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Categories_CategoryId",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Classifications_ClassificationId",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Publishers_PublisherId",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowingPolicies_MembershipTypes_MembershipTypeId",
                schema: "membership",
                table: "BorrowingPolicies");

            migrationBuilder.DropForeignKey(
                name: "FK_Branches_Institutions_InstitutionId",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropForeignKey(
                name: "FK_Branches_Libraries_LibraryId",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Categories_ParentCategoryId",
                schema: "catalog",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_Classifications_Classifications_ParentClassificationId",
                schema: "catalog",
                table: "Classifications");

            migrationBuilder.DropForeignKey(
                name: "FK_CopyStatusHistories_BookCopies_BookCopyId",
                schema: "inventory",
                table: "CopyStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_EventRegistrations_LibraryEvents_LibraryEventId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_EventRegistrations_Members_MemberId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FineAdjustments_FineCharges_FineChargeId",
                schema: "finance",
                table: "FineAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_FineCharges_Loans_LoanId",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropForeignKey(
                name: "FK_FineCharges_Members_MemberId",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceipts_PurchaseOrders_PurchaseOrderId",
                schema: "procurement",
                table: "GoodsReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Libraries_Institutions_InstitutionId",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropForeignKey(
                name: "FK_LibraryCards_Members_MemberId",
                schema: "members",
                table: "LibraryCards");

            migrationBuilder.DropForeignKey(
                name: "FK_LibraryEvents_Branches_BranchId",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanRenewals_Loans_LoanId",
                schema: "circulation",
                table: "LoanRenewals");

            migrationBuilder.DropForeignKey(
                name: "FK_Loans_BookCopies_BookCopyId",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Branches_BranchId",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Members_MemberId",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Branches_BranchId",
                schema: "library",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Branches_BranchId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Institutions_InstitutionId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_MembershipTypes_MembershipTypeId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Users_UserId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberStatusHistories_Members_MemberId",
                schema: "members",
                table: "MemberStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_OperatingHours_Branches_BranchId",
                schema: "library",
                table: "OperatingHours");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentAllocations_FineCharges_FineChargeId",
                schema: "finance",
                table: "PaymentAllocations");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentAllocations_Payments_PaymentId",
                schema: "finance",
                table: "PaymentAllocations");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Members_MemberId",
                schema: "finance",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderItems_PurchaseOrders_PurchaseOrderId",
                schema: "procurement",
                table: "PurchaseOrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Vendors_VendorId",
                schema: "procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ReservationHolds_BookCopies_BookCopyId",
                schema: "reservations",
                table: "ReservationHolds");

            migrationBuilder.DropForeignKey(
                name: "FK_ReservationHolds_Reservations_ReservationId",
                schema: "reservations",
                table: "ReservationHolds");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Books_BookId",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Branches_BranchId",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Members_MemberId",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnInspections_BookCopies_BookCopyId",
                schema: "circulation",
                table: "ReturnInspections");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnInspections_Loans_LoanId",
                schema: "circulation",
                table: "ReturnInspections");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                schema: "identity",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_Roles_RoleId",
                schema: "identity",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_StocktakeItems_BookCopies_BookCopyId",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_StocktakeItems_Locations_ExpectedLocationId",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_StocktakeItems_Locations_FoundLocationId",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_StocktakeItems_StocktakeSessions_StocktakeSessionId",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_StocktakeSessions_Branches_BranchId",
                schema: "inventory",
                table: "StocktakeSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                schema: "identity",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Users_UserId",
                schema: "identity",
                table: "UserRoles");

            migrationBuilder.DropTable(
                name: "AccessionSequences",
                schema: "inventory");

            migrationBuilder.DropTable(
                name: "EventAttendances",
                schema: "events");

            migrationBuilder.DropTable(
                name: "ExportJobs",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "GoodsReceiptItems",
                schema: "procurement");

            migrationBuilder.DropTable(
                name: "ImportRowErrors",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "IntegrationExecutionLogs",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "InventoryTransactions",
                schema: "inventory");

            migrationBuilder.DropTable(
                name: "MemberSequences",
                schema: "members");

            migrationBuilder.DropTable(
                name: "MembershipRenewals",
                schema: "members");

            migrationBuilder.DropTable(
                name: "NotificationPreferences",
                schema: "communication");

            migrationBuilder.DropTable(
                name: "ReadingProgressLogs",
                schema: "events");

            migrationBuilder.DropTable(
                name: "UserInvitations",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "ImportJobs",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "IntegrationConfigurations",
                schema: "integrations");

            migrationBuilder.DropTable(
                name: "ReadingProgramEnrollments",
                schema: "events");

            migrationBuilder.DropTable(
                name: "ReadingPrograms",
                schema: "events");

            migrationBuilder.DropIndex(
                name: "IX_Users_EmailVerificationToken",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PasswordResetToken",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TenantId_NormalizedEmail",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TenantId_NormalizedUsername",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_UserRoles_RoleId",
                schema: "identity",
                table: "UserRoles");

            migrationBuilder.DropIndex(
                name: "IX_Subjects_TenantId_Code",
                schema: "catalog",
                table: "Subjects");

            migrationBuilder.DropIndex(
                name: "IX_StocktakeItems_ExpectedLocationId",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropIndex(
                name: "IX_StocktakeItems_FoundLocationId",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropIndex(
                name: "IX_Roles_TenantId",
                schema: "identity",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_RolePermissions_PermissionId",
                schema: "identity",
                table: "RolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_ReturnInspections_LoanId",
                schema: "circulation",
                table: "ReturnInspections");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_TenantId_BookId_QueuePosition",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_TenantId_BookId_Status",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_TenantId_MemberId_Status",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_ReservationHolds_TenantId_BookCopyId_Status",
                schema: "reservations",
                table: "ReservationHolds");

            migrationBuilder.DropIndex(
                name: "IX_ReservationHolds_TenantId_HoldExpiresAtUtc_Status",
                schema: "reservations",
                table: "ReservationHolds");

            migrationBuilder.DropIndex(
                name: "IX_RefreshTokens_TenantId",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseRequests_TenantId_Status",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_TenantId_Status",
                schema: "procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_Payments_TenantId_MemberId",
                schema: "finance",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_PaymentAllocations_TenantId_FineChargeId",
                schema: "finance",
                table: "PaymentAllocations");

            migrationBuilder.DropIndex(
                name: "IX_PaymentAllocations_TenantId_PaymentId",
                schema: "finance",
                table: "PaymentAllocations");

            migrationBuilder.DropIndex(
                name: "IX_NotificationRecords_IsRead",
                schema: "communication",
                table: "NotificationRecords");

            migrationBuilder.DropIndex(
                name: "IX_NotificationRecords_UserId_IsRead",
                schema: "communication",
                table: "NotificationRecords");

            migrationBuilder.DropIndex(
                name: "IX_Members_BranchId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_InstitutionId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Locations_TenantId_BranchId_Code",
                schema: "library",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Loans_TenantId_BookCopyId_Status",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_Loans_TenantId_MemberId_Status",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_Loans_TenantId_Status_DueDateUtc",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEvents_TenantId_BranchId",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEvents_TenantId_StartDateTimeUtc",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEvents_TenantId_Status",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropIndex(
                name: "IX_Libraries_TenantId_InstitutionId_Code",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipts_TenantId_ReceiptNumber",
                schema: "procurement",
                table: "GoodsReceipts");

            migrationBuilder.DropIndex(
                name: "IX_FineCharges_ChargeDateUtc",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropIndex(
                name: "IX_FineCharges_TenantId_MemberId_Status",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropIndex(
                name: "IX_FineCharges_TenantId_Status",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropIndex(
                name: "IX_FineAdjustments_TenantId_FineChargeId",
                schema: "finance",
                table: "FineAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_EventRegistrations_LibraryEventId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_EventRegistrations_TenantId_LibraryEventId_MemberId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_EventRegistrations_TenantId_MemberId",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_EventRegistrations_TenantId_Status",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_DigitalResources_AccessPolicy",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropIndex(
                name: "IX_DigitalResources_Category",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropIndex(
                name: "IX_DigitalResources_Status",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropIndex(
                name: "IX_DigitalAccessLogs_Action",
                schema: "digital",
                table: "DigitalAccessLogs");

            migrationBuilder.DropIndex(
                name: "IX_DigitalAccessLogs_Outcome",
                schema: "digital",
                table: "DigitalAccessLogs");

            migrationBuilder.DropIndex(
                name: "IX_DigitalAccessLogs_UserId",
                schema: "digital",
                table: "DigitalAccessLogs");

            migrationBuilder.DropIndex(
                name: "IX_Classifications_ParentClassificationId",
                schema: "catalog",
                table: "Classifications");

            migrationBuilder.DropIndex(
                name: "IX_Branches_InstitutionId",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropIndex(
                name: "IX_Books_ClassificationId",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_TenantId_ISBN10",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_BookAuthors_BookId",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "procurement",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "TaxId",
                schema: "procurement",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "Website",
                schema: "procurement",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "AccessFailedCount",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailConfirmed",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailVerificationToken",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailVerificationTokenExpiresAtUtc",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LockoutEnabled",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LockoutEndUtc",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NormalizedEmail",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NormalizedUsername",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PasswordChangedAtUtc",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PasswordResetToken",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PasswordResetTokenExpiresAtUtc",
                schema: "identity",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "catalog",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "catalog",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "inventory",
                table: "StocktakeSessions");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "inventory",
                table: "StocktakeItems");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "identity",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "Scope",
                schema: "identity",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "CancelledAtUtc",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CancelledBy",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "FulfilledAtUtc",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "PickupDeadlineUtc",
                schema: "reservations",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "AllocatedBy",
                schema: "reservations",
                table: "ReservationHolds");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "reservations",
                table: "ReservationHolds");

            migrationBuilder.DropColumn(
                name: "CreatedByIp",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "RevokedAtUtc",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "RevokedReason",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "Author",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "BookId",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "Isbn",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "PurchaseOrderId",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "Quantity",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "ReviewDateUtc",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "ReviewNotes",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "ReviewedBy",
                schema: "procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                schema: "procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "ApprovedDateUtc",
                schema: "procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "ExpectedDeliveryDateUtc",
                schema: "procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "BookId",
                schema: "procurement",
                table: "PurchaseOrderItems");

            migrationBuilder.DropColumn(
                name: "PurchaseRequestId",
                schema: "procurement",
                table: "PurchaseOrderItems");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "catalog",
                table: "Publishers");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "catalog",
                table: "Publishers");

            migrationBuilder.DropColumn(
                name: "Country",
                schema: "catalog",
                table: "Publishers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "catalog",
                table: "Publishers");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "catalog",
                table: "Publishers");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "finance",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "finance",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "SpecialNotes",
                schema: "library",
                table: "OperatingHours");

            migrationBuilder.DropColumn(
                name: "IsRead",
                schema: "communication",
                table: "NotificationRecords");

            migrationBuilder.DropColumn(
                name: "NavigationUrl",
                schema: "communication",
                table: "NotificationRecords");

            migrationBuilder.DropColumn(
                name: "ReadAtUtc",
                schema: "communication",
                table: "NotificationRecords");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                schema: "communication",
                table: "NotificationRecords");

            migrationBuilder.DropColumn(
                name: "Category",
                schema: "membership",
                table: "MembershipTypes");

            migrationBuilder.DropColumn(
                name: "DurationMonths",
                schema: "membership",
                table: "MembershipTypes");

            migrationBuilder.DropColumn(
                name: "MembershipFee",
                schema: "membership",
                table: "MembershipTypes");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "membership",
                table: "MembershipTypes");

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "InstitutionId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "MemberCategory",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "OverdueLoansCount",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "TotalActiveLoans",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "circulation",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "AllowWaitlist",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "AllowedMembershipTypeIds",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "BannerImageUrl",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "CurrentAttendedCount",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "EligibilityNotes",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "EventType",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "OrganizerName",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "RegistrationCloseDateUtc",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "RegistrationOpenDateUtc",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "Venue",
                schema: "events",
                table: "LibraryEvents");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "members",
                table: "LibraryCards");

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "library",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "Country",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "StateOrProvince",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "Website",
                schema: "library",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "InvoiceAmount",
                schema: "procurement",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "InvoiceDateUtc",
                schema: "procurement",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                schema: "procurement",
                table: "GoodsReceipts");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "finance",
                table: "FineCharges");

            migrationBuilder.DropColumn(
                name: "CancellationReason",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropColumn(
                name: "CancelledAtUtc",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "events",
                table: "EventRegistrations");

            migrationBuilder.DropColumn(
                name: "AccessExpiryDateUtc",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "AccessPolicy",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "AllowedMembershipTypeIds",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "ArchivedAtUtc",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "AuthorName",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Category",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "ContentType",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "CoverImageUrl",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "DownloadCount",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "FileHashSha256",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "InstitutionId",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "IsDownloadAllowed",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Isbn",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Keywords",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Language",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "LibraryId",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "MaxDownloadCount",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "PublicationYear",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "PublishedAtUtc",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "PublisherName",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Subject",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Subtitle",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "UploadedByUserId",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "ViewCount",
                schema: "digital",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "DenialReason",
                schema: "digital",
                table: "DigitalAccessLogs");

            migrationBuilder.DropColumn(
                name: "Outcome",
                schema: "digital",
                table: "DigitalAccessLogs");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "digital",
                table: "DigitalAccessLogs");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "catalog",
                table: "Classifications");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "catalog",
                table: "Classifications");

            migrationBuilder.DropColumn(
                name: "ParentClassificationId",
                schema: "catalog",
                table: "Classifications");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "catalog",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "InstitutionId",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "library",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "ClassificationId",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "catalog",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "AcquisitionSource",
                schema: "inventory",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "inventory",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "inventory",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "BirthYear",
                schema: "catalog",
                table: "Authors");

            migrationBuilder.DropColumn(
                name: "DeathYear",
                schema: "catalog",
                table: "Authors");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "catalog",
                table: "Authors");

            migrationBuilder.DropColumn(
                name: "Website",
                schema: "catalog",
                table: "Authors");

            migrationBuilder.RenameColumn(
                name: "MaxCapacity",
                schema: "events",
                table: "LibraryEvents",
                newName: "MaxAttendees");

            migrationBuilder.RenameColumn(
                name: "IsRegistrationRequired",
                schema: "events",
                table: "LibraryEvents",
                newName: "IsPublished");

            migrationBuilder.RenameColumn(
                name: "CurrentRegisteredCount",
                schema: "events",
                table: "LibraryEvents",
                newName: "CurrentAttendees");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "catalog",
                table: "Subjects",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ConductedBy",
                schema: "inventory",
                table: "StocktakeSessions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ScannedBy",
                schema: "inventory",
                table: "StocktakeItems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                schema: "procurement",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChangedBy",
                schema: "members",
                table: "MemberStatusHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "library",
                table: "Libraries",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "MemberId",
                schema: "digital",
                table: "DigitalAccessLogs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChangedBy",
                schema: "inventory",
                table: "CopyStatusHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "catalog",
                table: "Classifications",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "catalog",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CoverImageUrl",
                schema: "catalog",
                table: "Books",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "identity",
                table: "Users",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                schema: "identity",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReturnInspections_LoanId",
                schema: "circulation",
                table: "ReturnInspections",
                column: "LoanId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TenantId",
                schema: "finance",
                table: "Payments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAllocations_TenantId",
                schema: "finance",
                table: "PaymentAllocations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEvents_StartDateTimeUtc",
                schema: "events",
                table: "LibraryEvents",
                column: "StartDateTimeUtc");

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEvents_TenantId",
                schema: "events",
                table: "LibraryEvents",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Libraries_TenantId_Code",
                schema: "library",
                table: "Libraries",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FineCharges_Status",
                schema: "finance",
                table: "FineCharges",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_FineCharges_TenantId",
                schema: "finance",
                table: "FineCharges",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_FineAdjustments_TenantId",
                schema: "finance",
                table: "FineAdjustments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_EventRegistrations_LibraryEventId_MemberId",
                schema: "events",
                table: "EventRegistrations",
                columns: new[] { "LibraryEventId", "MemberId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventRegistrations_TenantId",
                schema: "events",
                table: "EventRegistrations",
                column: "TenantId");
        }
    }
}
