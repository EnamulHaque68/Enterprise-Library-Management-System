using LMS.BuildingBlocks.Contracts.Analytics;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Catalog;
using LMS.BuildingBlocks.Contracts.Circulation;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Contracts.Dashboards;
using LMS.BuildingBlocks.Contracts.Digital;
using LMS.BuildingBlocks.Contracts.Events;
using LMS.BuildingBlocks.Contracts.Finance;
using LMS.BuildingBlocks.Contracts.ImportExport;
using LMS.BuildingBlocks.Contracts.Integrations;
using LMS.BuildingBlocks.Contracts.Inventory;
using LMS.BuildingBlocks.Contracts.Members;
using LMS.BuildingBlocks.Contracts.Organization;
using LMS.BuildingBlocks.Contracts.Platform;
using LMS.BuildingBlocks.Contracts.Procurement;
using LMS.BuildingBlocks.Contracts.Reports;
using LMS.BuildingBlocks.Contracts.Reservations;
using LMS.BuildingBlocks.Contracts.Roles;
using LMS.BuildingBlocks.Contracts.Search;
using LMS.BuildingBlocks.Contracts.Settings;
using LMS.BuildingBlocks.Contracts.Storage;
using LMS.BuildingBlocks.Contracts.Users;
using LMS.BuildingBlocks.Infrastructure.Analytics;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Catalog;
using LMS.BuildingBlocks.Infrastructure.Circulation;
using LMS.BuildingBlocks.Infrastructure.Communication;
using LMS.BuildingBlocks.Infrastructure.Dashboards;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Database;
using LMS.BuildingBlocks.Infrastructure.Digital;
using LMS.BuildingBlocks.Infrastructure.Events;
using LMS.BuildingBlocks.Infrastructure.Finance;
using LMS.BuildingBlocks.Infrastructure.Identity;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using LMS.BuildingBlocks.Infrastructure.Integrations;
using LMS.BuildingBlocks.Infrastructure.Inventory;
using LMS.BuildingBlocks.Infrastructure.Members;
using LMS.BuildingBlocks.Infrastructure.Organization;
using LMS.BuildingBlocks.Infrastructure.Platform;
using LMS.BuildingBlocks.Infrastructure.Procurement;
using LMS.BuildingBlocks.Infrastructure.Reports;
using LMS.BuildingBlocks.Infrastructure.Settings;
using LMS.BuildingBlocks.Infrastructure.Reservations;
using LMS.BuildingBlocks.Infrastructure.Search;
using LMS.BuildingBlocks.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LMS.BuildingBlocks.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddSingleton<IDatabaseConnectionFactory, SqlConnectionFactory>();

        // Identity & Security Options
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<LockoutOptions>(configuration.GetSection(LockoutOptions.SectionName));
        services.Configure<PasswordPolicyOptions>(configuration.GetSection(PasswordPolicyOptions.SectionName));

        // Identity & Security Services
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<IEmailService, EmailService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserInvitationService, UserInvitationService>();

        // Organization Management Services
        services.AddScoped<IInstitutionService, InstitutionService>();
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<IOrganizationHierarchyService, OrganizationHierarchyService>();

        // Catalog Services (Phase 10)
        services.AddSingleton<IIsbnValidator, IsbnValidator>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IPublisherService, PublisherService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IClassificationService, ClassificationService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<ILanguageService, LanguageService>();
        services.AddScoped<IPublicOpacService, PublicOpacService>();

        // Inventory Services (Phase 11)
        services.AddScoped<IBookCopyService, BookCopyService>();
        services.AddScoped<IAccessionService, AccessionService>();
        services.AddScoped<IBarcodeService, BarcodeService>();
        services.AddScoped<IPhysicalLocationService, PhysicalLocationService>();
        services.AddScoped<IInventoryTransactionService, InventoryTransactionService>();
        services.AddScoped<IStocktakeService, StocktakeService>();

        // Member & Membership Services (Phase 12 & 19)
        services.AddScoped<IMemberIdGenerator, MemberIdGenerator>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ILibraryCardService, LibraryCardService>();
        services.AddScoped<IMembershipTypeService, MembershipTypeService>();
        services.AddScoped<IMembershipLifecycleService, MembershipLifecycleService>();
        services.AddScoped<IMemberPortalService, MemberPortalService>();

        // Circulation Services (Phase 13)
        services.AddScoped<ICirculationService, CirculationService>();

        // Reservation & Queue Services (Phase 14)
        services.AddScoped<IReservationService, ReservationService>();

        // Finance & Payment Services (Phase 15)
        services.AddScoped<IFinanceService, FinanceService>();

        // Procurement Services (Phase 16)
        services.AddScoped<IProcurementService, ProcurementService>();

        // Storage & Digital Library Services (Phase 20)
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IDigitalLibraryService, DigitalLibraryService>();

        // Events & Reading Programs Services (Phase 21)
        services.AddScoped<ILibraryEventService, LibraryEventService>();
        services.AddScoped<IReadingProgramService, ReadingProgramService>();

        // Global Search, Import/Export & Integrations (Phase 22)
        services.AddScoped<IGlobalSearchService, GlobalSearchService>();
        services.AddScoped<IImportExportService, ImportExportService>();
        services.AddHttpClient<IIntegrationService, IntegrationService>();

        // Dashboards, Reports & Analytics (Phase 23)
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        // Audit, Settings & Platform Administration (Phase 24)
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ILibraryPolicyService, LibraryPolicyService>();
        services.AddScoped<IPlatformAdminService, PlatformAdminService>();

        // Communication & Notification Services (Phase 17)
        services.TryAddSingleton<IRealtimeNotifier, NullRealtimeNotifier>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddHostedService<LMS.BuildingBlocks.Infrastructure.BackgroundJobs.OutboxProcessorWorker>();
        services.AddHostedService<LMS.BuildingBlocks.Infrastructure.BackgroundJobs.ScheduledTasksWorker>();

        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? configuration.GetSection(DatabaseOptions.SectionName).GetValue<string>("ConnectionString");

        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddDbContext<LmsDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(LmsDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                });
                options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
            });
        }
        else
        {
            services.AddDbContext<LmsDbContext>(options =>
                options.UseInMemoryDatabase("LmsDb_Fallback"));
        }

        return services;
    }
}

