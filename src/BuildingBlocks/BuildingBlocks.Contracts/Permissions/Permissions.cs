namespace LMS.BuildingBlocks.Contracts.Permissions;

public static class Permissions
{
    public static class Users
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string Edit = "Users.Edit";
        public const string Delete = "Users.Delete";
        public const string ManageStatus = "Users.ManageStatus";
        public const string AssignRole = "Users.AssignRole";
    }

    public static class Roles
    {
        public const string View = "Roles.View";
        public const string Create = "Roles.Create";
        public const string Edit = "Roles.Edit";
        public const string Delete = "Roles.Delete";
        public const string AssignPermissions = "Roles.AssignPermissions";
        public const string Manage = "Roles.Manage";
    }

    public static class Invitations
    {
        public const string View = "Invitations.View";
        public const string Create = "Invitations.Create";
        public const string Revoke = "Invitations.Revoke";
    }

    public static class Institutions
    {
        public const string View = "Institutions.View";
        public const string Create = "Institutions.Create";
        public const string Edit = "Institutions.Edit";
        public const string Delete = "Institutions.Delete";
        public const string ManageStatus = "Institutions.ManageStatus";
    }

    public static class Libraries
    {
        public const string View = "Libraries.View";
        public const string Create = "Libraries.Create";
        public const string Edit = "Libraries.Edit";
        public const string Delete = "Libraries.Delete";
        public const string ManageStatus = "Libraries.ManageStatus";
    }

    public static class Branches
    {
        public const string View = "Branches.View";
        public const string Create = "Branches.Create";
        public const string Edit = "Branches.Edit";
        public const string Delete = "Branches.Delete";
        public const string ManageStatus = "Branches.ManageStatus";
        public const string ManageHours = "Branches.ManageHours";
    }

    public static class Organization
    {
        public const string ViewHierarchy = "Organization.ViewHierarchy";
    }

    public static class Catalog
    {
        public const string View = "Catalog.View";
        public const string Manage = "Catalog.Manage";
    }

    public static class Books
    {
        public const string View = "Books.View";
        public const string Create = "Books.Create";
        public const string Edit = "Books.Edit";
        public const string Delete = "Books.Delete";
        public const string Archive = "Books.Archive";
        public const string Restore = "Books.Restore";
    }

    public static class Authors
    {
        public const string View = "Authors.View";
        public const string Create = "Authors.Create";
        public const string Edit = "Authors.Edit";
        public const string Delete = "Authors.Delete";
    }

    public static class Publishers
    {
        public const string View = "Publishers.View";
        public const string Create = "Publishers.Create";
        public const string Edit = "Publishers.Edit";
        public const string Delete = "Publishers.Delete";
    }

    public static class Categories
    {
        public const string View = "Categories.View";
        public const string Manage = "Categories.Manage";
    }

    public static class Classifications
    {
        public const string View = "Classifications.View";
        public const string Manage = "Classifications.Manage";
    }

    public static class Subjects
    {
        public const string View = "Subjects.View";
        public const string Manage = "Subjects.Manage";
    }

    public static class Inventory
    {
        public const string View = "Inventory.View";
        public const string Manage = "Inventory.Manage";
    }

    public static class Copies
    {
        public const string View = "Copies.View";
        public const string Create = "Copies.Create";
        public const string Edit = "Copies.Edit";
        public const string Move = "Copies.Move";
        public const string UpdateStatus = "Copies.UpdateStatus";
        public const string UpdateCondition = "Copies.UpdateCondition";
        public const string Withdraw = "Copies.Withdraw";
        public const string Delete = "Copies.Delete";
    }

    public static class Accessions
    {
        public const string View = "Accessions.View";
        public const string Create = "Accessions.Create";
    }

    public static class Barcodes
    {
        public const string View = "Barcodes.View";
        public const string Manage = "Barcodes.Manage";
    }

    public static class PhysicalLocations
    {
        public const string View = "Locations.View";
        public const string Manage = "Locations.Manage";
    }

    public static class Stocktakes
    {
        public const string View = "Stocktakes.View";
        public const string Manage = "Stocktakes.Manage";
        public const string Finalize = "Stocktakes.Finalize";
    }

    public static class Members
    {
        public const string View = "Members.View";
        public const string Create = "Members.Create";
        public const string Edit = "Members.Edit";
        public const string Delete = "Members.Delete";
        public const string ManageStatus = "Members.ManageStatus";
        public const string LinkUser = "Members.LinkUser";
        public const string Manage = "Members.Manage";
    }

    public static class MembershipTypes
    {
        public const string View = "MembershipTypes.View";
        public const string Manage = "MembershipTypes.Manage";
    }

    public static class LibraryCards
    {
        public const string View = "LibraryCards.View";
        public const string Issue = "LibraryCards.Issue";
        public const string ManageStatus = "LibraryCards.ManageStatus";
    }

    public static class Memberships
    {
        public const string Renew = "Memberships.Renew";
    }

    public static class Circulation
    {
        public const string View = "Circulation.View";
        public const string Issue = "Circulation.Issue";
        public const string Return = "Circulation.Return";
        public const string Renew = "Circulation.Renew";
        public const string Manage = "Circulation.Manage";
    }

    public static class Reservations
    {
        public const string View = "Reservations.View";
        public const string Create = "Reservations.Create";
        public const string Cancel = "Reservations.Cancel";
        public const string Allocate = "Reservations.Allocate";
        public const string Fulfill = "Reservations.Fulfill";
        public const string Manage = "Reservations.Manage";
    }

    public static class Finance
    {
        public const string View = "Finance.View";
        public const string Collect = "Finance.Collect";
        public const string Assess = "Finance.Assess";
        public const string Waive = "Finance.Waive";
        public const string Adjust = "Finance.Adjust";
        public const string Manage = "Finance.Manage";
    }

    public static class Procurement
    {
        public const string View = "Procurement.View";
        public const string Request = "Procurement.Request";
        public const string Approve = "Procurement.Approve";
        public const string Order = "Procurement.Order";
        public const string Receive = "Procurement.Receive";
        public const string Manage = "Procurement.Manage";
    }

    public static class Notifications
    {
        public const string View = "Notifications.View";
        public const string Manage = "Notifications.Manage";
        public const string Templates = "Notifications.Templates";
        public const string Retry = "Notifications.Retry";
    }

    public static class Reports
    {
        public const string View = "Reports.View";
        public const string Export = "Reports.Export";
    }

    public static class Dashboards
    {
        public const string Platform = "Dashboards.Platform";
        public const string Institution = "Dashboards.Institution";
        public const string Branch = "Dashboards.Branch";
    }

    public static class Analytics
    {
        public const string View = "Analytics.View";
    }

    public static class Digital
    {
        public const string View = "Digital.View";
        public const string Create = "Digital.Create";
        public const string Edit = "Digital.Edit";
        public const string Delete = "Digital.Delete";
        public const string Upload = "Digital.Upload";
        public const string Publish = "Digital.Publish";
        public const string Download = "Digital.Download";
        public const string Manage = "Digital.Manage";
    }

    public static class Events
    {
        public const string View = "Events.View";
        public const string Create = "Events.Create";
        public const string Edit = "Events.Edit";
        public const string Delete = "Events.Delete";
        public const string Publish = "Events.Publish";
        public const string ManageAttendance = "Events.ManageAttendance";
        public const string ManagePrograms = "Events.ManagePrograms";
    }

    public static class Search
    {
        public const string Global = "Search.Global";
        public const string Advanced = "Search.Advanced";
    }

    public static class Imports
    {
        public const string View = "Imports.View";
        public const string Create = "Imports.Create";
        public const string Confirm = "Imports.Confirm";
        public const string Cancel = "Imports.Cancel";
    }

    public static class Exports
    {
        public const string View = "Exports.View";
        public const string Create = "Exports.Create";
        public const string Download = "Exports.Download";
    }

    public static class Integrations
    {
        public const string View = "Integrations.View";
        public const string Manage = "Integrations.Manage";
        public const string Execute = "Integrations.Execute";
        public const string ViewLogs = "Integrations.ViewLogs";
    }

    public static class Settings
    {
        public const string View = "Settings.View";
        public const string Manage = "Settings.Manage";
    }

    public static class AuditLogs
    {
        public const string View = "AuditLogs.View";
        public const string Export = "AuditLogs.Export";
    }

    public static class Policies
    {
        public const string View = "Policies.View";
        public const string Manage = "Policies.Manage";
    }

    public static class Platform
    {
        public const string View = "Platform.View";
        public const string Manage = "Platform.Manage";
        public const string Tenants = "Platform.Tenants";
    }

    public static class System
    {
        public const string Audit = "System.Audit";
        public const string Settings = "System.Settings";
    }

    public static IReadOnlyCollection<string> GetAllPermissions()
    {
        return new[]
        {
            Users.View, Users.Create, Users.Edit, Users.Delete, Users.ManageStatus, Users.AssignRole,
            Roles.View, Roles.Create, Roles.Edit, Roles.Delete, Roles.AssignPermissions, Roles.Manage,
            Invitations.View, Invitations.Create, Invitations.Revoke,
            Institutions.View, Institutions.Create, Institutions.Edit, Institutions.Delete, Institutions.ManageStatus,
            Libraries.View, Libraries.Create, Libraries.Edit, Libraries.Delete, Libraries.ManageStatus,
            Branches.View, Branches.Create, Branches.Edit, Branches.Delete, Branches.ManageStatus, Branches.ManageHours,
            Organization.ViewHierarchy,
            Catalog.View, Catalog.Manage,
            Books.View, Books.Create, Books.Edit, Books.Delete, Books.Archive, Books.Restore,
            Authors.View, Authors.Create, Authors.Edit, Authors.Delete,
            Publishers.View, Publishers.Create, Publishers.Edit, Publishers.Delete,
            Categories.View, Categories.Manage,
            Classifications.View, Classifications.Manage,
            Subjects.View, Subjects.Manage,
            Inventory.View, Inventory.Manage,
            Copies.View, Copies.Create, Copies.Edit, Copies.Move, Copies.UpdateStatus, Copies.UpdateCondition, Copies.Withdraw, Copies.Delete,
            Accessions.View, Accessions.Create,
            Barcodes.View, Barcodes.Manage,
            PhysicalLocations.View, PhysicalLocations.Manage,
            Stocktakes.View, Stocktakes.Manage, Stocktakes.Finalize,
            Members.View, Members.Create, Members.Edit, Members.Delete, Members.ManageStatus, Members.LinkUser, Members.Manage,
            MembershipTypes.View, MembershipTypes.Manage,
            LibraryCards.View, LibraryCards.Issue, LibraryCards.ManageStatus,
            Memberships.Renew,
            Circulation.View, Circulation.Issue, Circulation.Return, Circulation.Renew, Circulation.Manage,
            Reservations.View, Reservations.Create, Reservations.Cancel, Reservations.Allocate, Reservations.Fulfill, Reservations.Manage,
            Finance.View, Finance.Collect, Finance.Assess, Finance.Waive, Finance.Adjust, Finance.Manage,
            Procurement.View, Procurement.Request, Procurement.Approve, Procurement.Order, Procurement.Receive, Procurement.Manage,
            Notifications.View, Notifications.Manage, Notifications.Templates, Notifications.Retry,
            Digital.View, Digital.Create, Digital.Edit, Digital.Delete, Digital.Upload, Digital.Publish, Digital.Download, Digital.Manage,
            Events.View, Events.Create, Events.Edit, Events.Delete, Events.Publish, Events.ManageAttendance, Events.ManagePrograms,
            Search.Global, Search.Advanced,
            Imports.View, Imports.Create, Imports.Confirm, Imports.Cancel,
            Exports.View, Exports.Create, Exports.Download,
            Integrations.View, Integrations.Manage, Integrations.Execute, Integrations.ViewLogs,
            Reports.View, Reports.Export,
            Dashboards.Platform, Dashboards.Institution, Dashboards.Branch,
            Analytics.View,
            Settings.View, Settings.Manage,
            AuditLogs.View, AuditLogs.Export,
            Policies.View, Policies.Manage,
            Platform.View, Platform.Manage, Platform.Tenants,
            System.Audit, System.Settings
        };
    }
}
