using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddTrackingUrlToLink : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "TrackingUrl",
            table: "Links",
            type: "nvarchar(2048)",
            maxLength: 2048,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TrackingUrl",
            table: "Links");
    }
}
