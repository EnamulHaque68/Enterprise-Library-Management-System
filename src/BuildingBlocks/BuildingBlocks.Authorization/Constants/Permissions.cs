namespace LMS.BuildingBlocks.Authorization.Constants;

public static class Permissions
{
    public static class Users
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Users.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Users.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Users.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Users.Delete;
        public const string ManageStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Users.ManageStatus;
        public const string AssignRole = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Users.AssignRole;
    }

    public static class Roles
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Roles.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Roles.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Roles.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Roles.Delete;
        public const string AssignPermissions = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Roles.AssignPermissions;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Roles.Manage;
    }

    public static class Invitations
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Invitations.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Invitations.Create;
        public const string Revoke = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Invitations.Revoke;
    }

    public static class Institutions
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Institutions.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Institutions.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Institutions.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Institutions.Delete;
        public const string ManageStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Institutions.ManageStatus;
    }

    public static class Libraries
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Libraries.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Libraries.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Libraries.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Libraries.Delete;
        public const string ManageStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Libraries.ManageStatus;
    }

    public static class Branches
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Branches.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Branches.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Branches.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Branches.Delete;
        public const string ManageStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Branches.ManageStatus;
        public const string ManageHours = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Branches.ManageHours;
    }

    public static class Organization
    {
        public const string ViewHierarchy = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Organization.ViewHierarchy;
    }

    public static class Catalog
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Catalog.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Catalog.Manage;
    }

    public static class Books
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Books.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Books.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Books.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Books.Delete;
        public const string Archive = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Books.Archive;
        public const string Restore = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Books.Restore;
    }

    public static class Authors
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Authors.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Authors.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Authors.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Authors.Delete;
    }

    public static class Publishers
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Publishers.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Publishers.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Publishers.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Publishers.Delete;
    }

    public static class Categories
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Categories.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Categories.Manage;
    }

    public static class Classifications
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Classifications.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Classifications.Manage;
    }

    public static class Subjects
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Subjects.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Subjects.Manage;
    }

    public static class Copies
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.Edit;
        public const string Move = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.Move;
        public const string UpdateStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.UpdateStatus;
        public const string UpdateCondition = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.UpdateCondition;
        public const string Withdraw = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.Withdraw;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Copies.Delete;
    }

    public static class Accessions
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Accessions.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Accessions.Create;
    }

    public static class Barcodes
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Barcodes.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Barcodes.Manage;
    }

    public static class PhysicalLocations
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.PhysicalLocations.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.PhysicalLocations.Manage;
    }

    public static class Stocktakes
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Stocktakes.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Stocktakes.Manage;
        public const string Finalize = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Stocktakes.Finalize;
    }

    public static class Members
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.Create;
        public const string Edit = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.Edit;
        public const string Delete = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.Delete;
        public const string ManageStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.ManageStatus;
        public const string LinkUser = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.LinkUser;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Members.Manage;
    }

    public static class MembershipTypes
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.MembershipTypes.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.MembershipTypes.Manage;
    }

    public static class LibraryCards
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.LibraryCards.View;
        public const string Issue = LMS.BuildingBlocks.Contracts.Permissions.Permissions.LibraryCards.Issue;
        public const string ManageStatus = LMS.BuildingBlocks.Contracts.Permissions.Permissions.LibraryCards.ManageStatus;
    }

    public static class Memberships
    {
        public const string Renew = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Memberships.Renew;
    }

    public static class Circulation
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Circulation.View;
        public const string Issue = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Circulation.Issue;
        public const string Return = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Circulation.Return;
        public const string Renew = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Circulation.Renew;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Circulation.Manage;
    }

    public static class Reservations
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Reservations.View;
        public const string Create = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Reservations.Create;
        public const string Cancel = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Reservations.Cancel;
        public const string Allocate = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Reservations.Allocate;
        public const string Fulfill = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Reservations.Fulfill;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Reservations.Manage;
    }

    public static class Finance
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Finance.View;
        public const string Collect = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Finance.Collect;
        public const string Assess = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Finance.Assess;
        public const string Waive = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Finance.Waive;
        public const string Adjust = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Finance.Adjust;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Finance.Manage;
    }

    public static class Procurement
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Procurement.View;
        public const string Request = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Procurement.Request;
        public const string Approve = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Procurement.Approve;
        public const string Order = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Procurement.Order;
        public const string Receive = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Procurement.Receive;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Procurement.Manage;
    }

    public static class Notifications
    {
        public const string View = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Notifications.View;
        public const string Manage = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Notifications.Manage;
        public const string Templates = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Notifications.Templates;
        public const string Retry = LMS.BuildingBlocks.Contracts.Permissions.Permissions.Notifications.Retry;
    }

    public static IReadOnlyCollection<string> GetAllPermissions() =>
        LMS.BuildingBlocks.Contracts.Permissions.Permissions.GetAllPermissions();
}
