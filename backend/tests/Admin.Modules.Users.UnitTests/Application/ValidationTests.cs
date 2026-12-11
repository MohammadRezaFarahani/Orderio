using Admin.BuildingBlocks.Application;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Application.Auth;
using Admin.Modules.Users.Application.Tenants;
using System.Globalization;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Admin.Modules.Users.UnitTests.Application;

/// <summary>Exercises the real CQRS pipeline (ISender + behaviors + validators) with substituted ports.</summary>
public class ValidationTests
{
    static ValidationTests() => ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("fa");

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication(Modules.Users.Application.AssemblyReference.Assembly);
        services.AddSingleton(TimeProvider.System);
        services.AddScoped(_ => Substitute.For<IIdentityService>());
        services.AddScoped(_ => Substitute.For<IUserRepository>());
        services.AddScoped(_ => Substitute.For<ITenantRepository>());
        services.AddScoped(_ => Substitute.For<IUnitOfWork>());
        services.AddScoped(_ => Substitute.For<ITokenService>());
        services.AddScoped(_ => Substitute.For<IRefreshTokenRepository>());
        services.AddScoped(_ => Substitute.For<BuildingBlocks.Application.Abstractions.ITenantContext>());
        services.AddScoped(_ => Substitute.For<BuildingBlocks.Application.Abstractions.ITenantContextSetter>());
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Invalid_register_command_is_rejected_by_the_pipeline_with_field_errors()
    {
        using var provider = BuildProvider();
        var sender = provider.CreateScope().ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new RegisterCommand("not-an-email", "weak", "", "B"));

        Assert.True(result.IsFailure);
        var validation = Assert.IsType<ValidationError>(result.Error);
        Assert.Contains(validation.Errors, e => e.Code == nameof(RegisterCommand.Email));
        Assert.Contains(validation.Errors, e => e.Code == nameof(RegisterCommand.Password));
        Assert.Contains(validation.Errors, e => e.Code == nameof(RegisterCommand.FirstName));
    }

    [Fact]
    public async Task Non_generic_command_results_also_get_validation()
    {
        using var provider = BuildProvider();
        var sender = provider.CreateScope().ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new LogoutCommand(string.Empty));

        Assert.IsType<ValidationError>(result.Error);
    }

    [Theory]
    [InlineData("system")]
    [InlineData("Has Space")]
    [InlineData("-bad")]
    public async Task Tenant_code_rules(string code)
    {
        using var provider = BuildProvider();
        var sender = provider.CreateScope().ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new CreateTenantCommand(code, "N", "a@b.com", "Passw0rd1", "A", "B"));

        var validation = Assert.IsType<ValidationError>(result.Error);
        Assert.Contains(validation.Errors, e => e.Code == nameof(CreateTenantCommand.Code));
    }

    [Fact]
    public async Task Validation_messages_are_persian_and_codes_stay_english()
    {
        using var provider = BuildProvider();
        var sender = provider.CreateScope().ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new RegisterCommand(string.Empty, "weak", "A", "B"));

        var validation = Assert.IsType<ValidationError>(result.Error);
        Assert.All(validation.Errors, e =>
        {
            Assert.Matches("[؀-ۿ]", e.Description);   // Persian text (built-in and custom messages)
            Assert.Matches("^[A-Za-z]+$", e.Code);              // machine-readable field code is unchanged
        });

        Assert.Contains(validation.Errors, e => e.Code == "Password" && e.Description.Contains("رمز عبور"));
        Assert.Contains(validation.Errors, e => e.Code == "Email" && e.Description.Contains("ایمیل"));
    }
}
