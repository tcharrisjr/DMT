using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class RenameDisplayTextToName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DisplayText",
            table: "Links",
            newName: "Name");

        migrationBuilder.AlterColumn<string>(
            name: "Url",
            table: "Links",
            type: "nvarchar(2048)",
            maxLength: 2048,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(800)",
            oldMaxLength: 800);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Name",
            table: "Links",
            newName: "DisplayText");

        migrationBuilder.AlterColumn<string>(
            name: "Url",
            table: "Links",
            type: "nvarchar(800)",
            maxLength: 800,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(2048)",
            oldMaxLength: 2048);
    }
}
