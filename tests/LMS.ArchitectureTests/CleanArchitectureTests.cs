using System.Reflection;
using FluentAssertions;
using LMS.BuildingBlocks.Application.CQRS;
using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Tenancy;
using LMS.BuildingBlocks.Domain.Entities;
using LMS.BuildingBlocks.Infrastructure.Database;
using Xunit;

namespace LMS.ArchitectureTests;

public class CleanArchitectureTests
{
    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(ICommand).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(DatabaseOptions).Assembly;
    private static readonly Assembly CommonAssembly = typeof(Result).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(ITenantContext).Assembly;

    [Fact]
    public void Domain_ShouldNotReference_Application()
    {
        var referencedAssemblies = DomainAssembly.GetReferencedAssemblies();
        referencedAssemblies.Should().NotContain(a => a.Name == ApplicationAssembly.GetName().Name);
    }

    [Fact]
    public void Domain_ShouldNotReference_Infrastructure()
    {
        var referencedAssemblies = DomainAssembly.GetReferencedAssemblies();
        referencedAssemblies.Should().NotContain(a => a.Name == InfrastructureAssembly.GetName().Name);
    }

    [Fact]
    public void Domain_ShouldNotReference_HostApi()
    {
        var referencedAssemblies = DomainAssembly.GetReferencedAssemblies();
        referencedAssemblies.Should().NotContain(a => a.Name == "LMS.Api");
    }

    [Fact]
    public void Common_ShouldNotReference_OtherBuildingBlocks()
    {
        var referencedAssemblies = CommonAssembly.GetReferencedAssemblies();
        referencedAssemblies.Should().NotContain(a => a.Name!.StartsWith("LMS.BuildingBlocks") && a.Name != CommonAssembly.GetName().Name);
    }

    [Fact]
    public void Contracts_ShouldNotReference_InfrastructureOrApi()
    {
        var referencedAssemblies = ContractsAssembly.GetReferencedAssemblies();
        referencedAssemblies.Should().NotContain(a => a.Name == InfrastructureAssembly.GetName().Name);
        referencedAssemblies.Should().NotContain(a => a.Name == "LMS.Api");
    }

    [Fact]
    public void Application_ShouldNotReference_InfrastructureOrApi()
    {
        var referencedAssemblies = ApplicationAssembly.GetReferencedAssemblies();
        referencedAssemblies.Should().NotContain(a => a.Name == InfrastructureAssembly.GetName().Name);
        referencedAssemblies.Should().NotContain(a => a.Name == "LMS.Api");
    }

    [Fact]
    public void AllEntitiesInDomain_ShouldInheritFromIEntity()
    {
        var entityTypes = DomainAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.Contains("Entities"))
            .ToList();

        foreach (var type in entityTypes)
        {
            typeof(IEntity).IsAssignableFrom(type).Should().BeTrue($"{type.Name} must implement IEntity");
        }
    }

    [Fact]
    public void ApiControllers_ShouldNotDependDirectlyOnDbContext()
    {
        var apiAssembly = typeof(LMS.Api.Controllers.BaseApiController).Assembly;
        var controllerTypes = apiAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Controller", StringComparison.Ordinal))
            .ToList();

        foreach (var controller in controllerTypes)
        {
            var ctors = controller.GetConstructors();
            foreach (var ctor in ctors)
            {
                ctor.GetParameters()
                    .Select(p => p.ParameterType)
                    .Should().NotContain(t => typeof(Microsoft.EntityFrameworkCore.DbContext).IsAssignableFrom(t),
                        $"{controller.Name} should delegate persistence to application/contract services rather than injecting DbContext directly.");
            }
        }
    }
}
