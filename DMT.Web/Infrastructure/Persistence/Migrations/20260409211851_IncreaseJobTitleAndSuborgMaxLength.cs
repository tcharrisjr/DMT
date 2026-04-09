using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class IncreaseJobTitleAndSuborgMaxLength : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Suborganization",
            table: "Accounts",
            type: "nvarchar(1024)",
            maxLength: 1024,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(64)",
            oldMaxLength: 64,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "JobTitle",
            table: "Accounts",
            type: "nvarchar(1024)",
            maxLength: 1024,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(64)",
            oldMaxLength: 64,
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Suborganization",
            table: "Accounts",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(1024)",
            oldMaxLength: 1024,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "JobTitle",
            table: "Accounts",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(1024)",
            oldMaxLength: 1024,
            oldNullable: true);
    }
}
