using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class RemoveLinkAuditTrail : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Links_Accounts_CreatedById",
            table: "Links");

        migrationBuilder.DropForeignKey(
            name: "FK_Links_Accounts_ModifiedById",
            table: "Links");

        migrationBuilder.DropIndex(
            name: "IX_Links_CreatedById",
            table: "Links");

        migrationBuilder.DropIndex(
            name: "IX_Links_ModifiedById",
            table: "Links");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Links");

        migrationBuilder.DropColumn(
            name: "CreatedOn",
            table: "Links");

        migrationBuilder.DropColumn(
            name: "ModifiedById",
            table: "Links");

        migrationBuilder.DropColumn(
            name: "ModifiedOn",
            table: "Links");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Links",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<DateTime>(
            name: "CreatedOn",
            table: "Links",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<Guid>(
            name: "ModifiedById",
            table: "Links",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<DateTime>(
            name: "ModifiedOn",
            table: "Links",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.CreateIndex(
            name: "IX_Links_CreatedById",
            table: "Links",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Links_ModifiedById",
            table: "Links",
            column: "ModifiedById");

        migrationBuilder.AddForeignKey(
            name: "FK_Links_Accounts_CreatedById",
            table: "Links",
            column: "CreatedById",
            principalTable: "Accounts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Links_Accounts_ModifiedById",
            table: "Links",
            column: "ModifiedById",
            principalTable: "Accounts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
