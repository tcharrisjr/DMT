using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddCampaignIdToClick : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CampaignId",
            table: "Clicks",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_Clicks_CampaignId",
            table: "Clicks",
            column: "CampaignId");

        migrationBuilder.AddForeignKey(
            name: "FK_Clicks_Campaigns_CampaignId",
            table: "Clicks",
            column: "CampaignId",
            principalTable: "Campaigns",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Clicks_Campaigns_CampaignId",
            table: "Clicks");

        migrationBuilder.DropIndex(
            name: "IX_Clicks_CampaignId",
            table: "Clicks");

        migrationBuilder.DropColumn(
            name: "CampaignId",
            table: "Clicks");
    }
}
