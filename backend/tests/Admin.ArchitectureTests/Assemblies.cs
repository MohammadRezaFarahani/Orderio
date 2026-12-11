using System.Reflection;
using Admin.BuildingBlocks.Application;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Infrastructure;

namespace Admin.ArchitectureTests;

internal static class Assemblies
{
    public static readonly Assembly BuildingBlocksDomain = typeof(Result).Assembly;
    public static readonly Assembly BuildingBlocksApplication = typeof(DependencyInjection).Assembly;
    public static readonly Assembly UsersDomain = typeof(Roles).Assembly;
    public static readonly Assembly UsersApplication = Modules.Users.Application.AssemblyReference.Assembly;
    public static readonly Assembly UsersInfrastructure = typeof(UsersModule).Assembly;
    public static readonly Assembly UsersPresentation = Modules.Users.Presentation.AssemblyReference.Assembly;
}
