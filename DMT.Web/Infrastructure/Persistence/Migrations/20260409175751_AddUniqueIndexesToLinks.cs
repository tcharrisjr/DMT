using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddUniqueIndexesToLinks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Links_CampaignId_Name",
            table: "Links",
            columns: new[] { "CampaignId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Links_CampaignId_Url",
            table: "Links",
            columns: new[] { "CampaignId", "Url" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Links_CampaignId_Name",
            table: "Links");

        migrationBuilder.DropIndex(
            name: "IX_Links_CampaignId_Url",
            table: "Links");
    }
}
