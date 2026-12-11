using System.Reflection;
using NetArchTest.Rules;

namespace Admin.ArchitectureTests;

/// <summary>Enforces the Clean Architecture dependency rule inside every module and building block.</summary>
public class LayerDependencyTests
{
    private const string Ef = "Microsoft.EntityFrameworkCore";
    private const string AspNetHttp = "Microsoft.AspNetCore.Http";

    [Fact]
    public void BuildingBlocks_Domain_has_no_outward_dependencies() =>
        AssertNoDependency(Assemblies.BuildingBlocksDomain,
            "Admin.BuildingBlocks.Application", "Admin.BuildingBlocks.Infrastructure", "Admin.BuildingBlocks.Presentation", Ef, AspNetHttp);

    [Fact]
    public void BuildingBlocks_Application_does_not_depend_on_infrastructure_or_presentation() =>
        AssertNoDependency(Assemblies.BuildingBlocksApplication,
            "Admin.BuildingBlocks.Infrastructure", "Admin.BuildingBlocks.Presentation", Ef, AspNetHttp);

    [Fact]
    public void Users_Domain_does_not_depend_on_other_layers_or_frameworks() =>
        AssertNoDependency(Assemblies.UsersDomain,
            "Admin.Modules.Users.Application", "Admin.Modules.Users.Infrastructure", "Admin.Modules.Users.Presentation",
            "Admin.BuildingBlocks.Application", "Admin.BuildingBlocks.Infrastructure", Ef, AspNetHttp);

    [Fact]
    public void Users_Application_does_not_depend_on_infrastructure_or_presentation() =>
        AssertNoDependency(Assemblies.UsersApplication,
            "Admin.Modules.Users.Infrastructure", "Admin.Modules.Users.Presentation",
            "Admin.BuildingBlocks.Infrastructure", "Admin.BuildingBlocks.Presentation", Ef, AspNetHttp);

    [Fact]
    public void Users_Presentation_does_not_depend_on_infrastructure() =>
        AssertNoDependency(Assemblies.UsersPresentation,
            "Admin.Modules.Users.Infrastructure", "Admin.BuildingBlocks.Infrastructure", Ef);

    [Fact]
    public void Users_Infrastructure_does_not_depend_on_presentation() =>
        AssertNoDependency(Assemblies.UsersInfrastructure, "Admin.Modules.Users.Presentation", "Admin.BuildingBlocks.Presentation");

    private static void AssertNoDependency(Assembly assembly, params string[] forbidden)
    {
        var result = Types.InAssembly(assembly).ShouldNot().HaveDependencyOnAny(forbidden).GetResult();

        Assert.True(
            result.IsSuccessful,
            $"{assembly.GetName().Name} must not depend on [{string.Join(", ", forbidden)}]. Offending types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
