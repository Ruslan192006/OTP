using Microsoft.EntityFrameworkCore.Migrations;

namespace FitnessClub.Migrations;

public partial class AllowRepeatedAttendances : Migration
{
    private const string IndexName = "IX_attendances_client_id_group_session_id";

    protected override void Up(MigrationBuilder migrationBuilder) => RecreateIndex(migrationBuilder, unique: false);

    protected override void Down(MigrationBuilder migrationBuilder) => RecreateIndex(migrationBuilder, unique: true);

    private static void RecreateIndex(MigrationBuilder migrationBuilder, bool unique)
    {
        migrationBuilder.DropIndex(name: IndexName, table: "attendances");
        migrationBuilder.CreateIndex(name: IndexName, table: "attendances",
            columns: new[] { "client_id", "group_session_id" }, unique: unique);
    }
}
