using System.Text;
using LMS.Api.Hubs;
using LMS.Api.Middleware;
using LMS.Api.Options;
using LMS.BuildingBlocks.Application;
using LMS.BuildingBlocks.Authorization;
using LMS.BuildingBlocks.Common;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Communication;
using LMS.BuildingBlocks.Infrastructure;
using LMS.BuildingBlocks.Messaging;
using LMS.BuildingBlocks.MultiTenancy;
using LMS.BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Load & Configure Options
builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection(ApiOptions.SectionName));
var corsOptions = builder.Configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>() ?? new CorsOptions();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultCorsPolicy", policy =>
    {
        policy.WithOrigins(corsOptions.AllowedOrigins)
              .WithMethods(corsOptions.AllowedMethods)
              .WithHeaders(corsOptions.AllowedHeaders);

        if (corsOptions.AllowCredentials)
        {
            policy.AllowCredentials();
        }
    });
});

// Configure JWT Authentication
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtOptions.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtOptions.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1)
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// Configure BuildingBlocks Services
builder.Services.AddBuildingBlocksCommon();
builder.Services.AddBuildingBlocksApplication(typeof(Program).Assembly);
builder.Services.AddBuildingBlocksMultiTenancy();
builder.Services.AddBuildingBlocksAuthorization();
builder.Services.AddBuildingBlocksMessaging();
builder.Services.AddBuildingBlocksObservability();
builder.Services.AddBuildingBlocksInfrastructure(builder.Configuration);

// Configure SignalR Real-Time Communication (Phase 17)
builder.Services.AddSignalR();
builder.Services.AddSingleton<IRealtimeNotifier, SignalrRealtimeNotifier>();

// Add Controllers & ProblemDetails
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LMS Enterprise Multi-Tenant SaaS API",
        Version = "v1",
        Description = "ASP.NET Core Web API for Enterprise Library Management System"
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token obtained from POST /api/v1/auth/login"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP Request Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCorrelationId();
app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseRouting();
app.UseCors("DefaultCorsPolicy");

if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "LMS Enterprise API v1");
        options.RoutePrefix = "swagger";
    });
}

// Authentication must run before Multi-Tenancy so JwtClaimTenantResolver inspects a validated ClaimsPrincipal
app.UseAuthentication();
app.UseMultiTenancy();
app.UseAuthorization();

// Health Check Endpoints
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// Controllers & SignalR Hubs
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

// Database Seeding
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LMS.BuildingBlocks.Infrastructure.Data.LmsDbContext>();
    var tenantContext = scope.ServiceProvider.GetService<LMS.BuildingBlocks.Contracts.Tenancy.ITenantContext>() as LMS.BuildingBlocks.MultiTenancy.Context.TenantContext;
    tenantContext?.EnableBypass();
    var logger = scope.ServiceProvider.GetService<ILogger<Program>>();
    try
    {
        await LMS.BuildingBlocks.Infrastructure.Data.Seeding.LmsDbContextSeeder.SeedAsync(context, logger);

        // Hydrate ITenantStore with active database tenants for fast validated middleware resolution
        var tenantStore = scope.ServiceProvider.GetService<LMS.BuildingBlocks.MultiTenancy.Stores.ITenantStore>();
        if (tenantStore is not null)
        {
            var dbTenants = await context.Tenants
                .IgnoreQueryFilters()
                .AsNoTracking()
                .ToListAsync();
            foreach (var t in dbTenants)
            {
                tenantStore.Upsert(new LMS.BuildingBlocks.MultiTenancy.Stores.TenantInfo(
                    t.Id, t.Code, t.Name, t.Status, t.CustomDomain));
            }
        }
    }
    catch (Exception ex)
    {
        logger?.LogError(ex, "An error occurred while seeding the database.");
    }
    finally
    {
        tenantContext?.DisableBypass();
    }
}

app.Run();

public partial class Program { }
