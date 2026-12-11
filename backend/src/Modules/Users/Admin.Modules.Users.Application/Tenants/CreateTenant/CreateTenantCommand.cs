using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Tenants;

public sealed record CreateTenantCommand(
    string Code,
    string Name,
    string AdminEmail,
    string AdminPassword,
    string AdminFirstName,
    string AdminLastName) : ICommand<TenantResponse>;
