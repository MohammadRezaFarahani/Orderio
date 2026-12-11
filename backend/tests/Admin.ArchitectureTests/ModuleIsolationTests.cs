namespace Admin.ArchitectureTests;

/// <summary>Modules may only talk to each other through (future) *.Contracts assemblies, never directly.</summary>
public class ModuleIsolationTests
{
    [Fact]
    public void Modules_do_not_reference_other_modules()
    {
        var moduleAssemblies = new[]
        {
            Assemblies.UsersDomain, Assemblies.UsersApplication, Assemblies.UsersInfrastructure, Assemblies.UsersPresentation,
        };

        var violations = new List<string>();
        foreach (var assembly in moduleAssemblies)
        {
            var ownModule = ModuleOf(assembly.GetName().Name!);
            foreach (var reference in assembly.GetReferencedAssemblies())
            {
                var referenced = reference.Name!;
                if (!referenced.StartsWith("Admin.Modules.", StringComparison.Ordinal))
                {
                    continue;
                }

                var isOwn = ModuleOf(referenced) == ownModule;
                var isContracts = referenced.EndsWith(".Contracts", StringComparison.Ordinal);
                if (!isOwn && !isContracts)
                {
                    violations.Add($"{assembly.GetName().Name} -> {referenced}");
                }
            }
        }

        Assert.True(violations.Count == 0, "Cross-module references found: " + string.Join("; ", violations));
    }

    // "Admin.Modules.Users.Domain" -> "Users"
    private static string ModuleOf(string assemblyName) => assemblyName.Split('.')[2];
}
