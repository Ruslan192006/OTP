using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FitnessClub.Data;

public static class DatabaseUpgrade
{
    private const string ArchiveBaseline = "20261126114850_FixDateTimeColumns324234";
    private const string LegacyBaseline = "20261112093846_I2";

    public static void Apply(DataContext context)
    {
        var applied = context.Database.GetAppliedMigrations().ToHashSet();
        if (applied.Contains(ArchiveBaseline) || !applied.Contains(LegacyBaseline))
        {
            context.Database.Migrate();
            return;
        }

        // The original local database already has the initial schema under different migration IDs.
        // Apply only migrations after the archive's initial schema.
        if (context.Database.GetMigrations().All(id => id == ArchiveBaseline || applied.Contains(id)))
            return;

        using var transaction = context.Database.BeginTransaction();
        context.Database.ExecuteSqlRaw("SELECT pg_advisory_xact_lock(461228382012)");
        var script = context.GetService<IMigrator>().GenerateScript(fromMigration: ArchiveBaseline,
            options: MigrationsSqlGenerationOptions.Idempotent | MigrationsSqlGenerationOptions.NoTransactions);
        context.Database.ExecuteSqlRaw(script);
        transaction.Commit();
    }
}
