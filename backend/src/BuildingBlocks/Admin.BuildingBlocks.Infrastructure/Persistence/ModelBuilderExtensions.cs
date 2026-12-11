using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Admin.BuildingBlocks.Infrastructure.Persistence;

public static partial class ModelBuilderExtensions
{
    private const string NpgsqlProvider = "Npgsql.EntityFrameworkCore.PostgreSQL";

    /// <summary>
    /// PostgreSQL only: converts explicitly named tables (e.g. Identity's) to snake_case, because the
    /// snake-case naming convention does not touch names set with <c>ToTable("...")</c>.
    /// </summary>
    public static ModelBuilder ApplySnakeCaseTableNames(this ModelBuilder builder, DatabaseFacade database)
    {
        if (database.ProviderName != NpgsqlProvider)
        {
            return builder;
        }

        foreach (var entity in builder.Model.GetEntityTypes())
        {
            if (entity.GetTableName() is { } table)
            {
                entity.SetTableName(ToSnakeCase(table));
            }
        }

        return builder;
    }

    private static string ToSnakeCase(string name) => WordBoundary().Replace(name, "$1_$2").ToLowerInvariant();

    [GeneratedRegex("([a-z0-9])([A-Z])")]
    private static partial Regex WordBoundary();
}
