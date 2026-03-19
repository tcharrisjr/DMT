using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                RowId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Uid = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                PersonaType = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Rank = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Service = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                Organization = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                Suborganization = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                Division = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                JobTitle = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                EmailAddress = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Accounts", x => x.RowId);
                table.UniqueConstraint("AK_Accounts_Id", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                RowId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.RowId);
                table.UniqueConstraint("AK_Roles_Id", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Campaigns",
            columns: table => new
            {
                RowId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Audience = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Type = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Campaigns", x => x.RowId);
                table.UniqueConstraint("AK_Campaigns_Id", x => x.Id);
                table.ForeignKey(
                    name: "FK_Campaigns_Accounts_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Campaigns_Accounts_ModifiedById",
                    column: x => x.ModifiedById,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AccountRoles",
            columns: table => new
            {
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountRoles", x => new { x.AccountId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AccountRoles_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AccountRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Links",
            columns: table => new
            {
                RowId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Url = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                DisplayText = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Links", x => x.RowId);
                table.UniqueConstraint("AK_Links_Id", x => x.Id);
                table.ForeignKey(
                    name: "FK_Links_Accounts_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Links_Accounts_ModifiedById",
                    column: x => x.ModifiedById,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Links_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Templates",
            columns: table => new
            {
                RowId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Subject = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Body = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Templates", x => x.RowId);
                table.UniqueConstraint("AK_Templates_Id", x => x.Id);
                table.ForeignKey(
                    name: "FK_Templates_Accounts_CreatedById",
                    column: x => x.CreatedById,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Templates_Accounts_ModifiedById",
                    column: x => x.ModifiedById,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Templates_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AccountTemplates",
            columns: table => new
            {
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountTemplates", x => new { x.AccountId, x.TemplateId });
                table.ForeignKey(
                    name: "FK_AccountTemplates_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AccountTemplates_Templates_TemplateId",
                    column: x => x.TemplateId,
                    principalTable: "Templates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Clicks",
            columns: table => new
            {
                RowId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LinkId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clicks", x => x.RowId);
                table.ForeignKey(
                    name: "FK_Clicks_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Clicks_Links_LinkId",
                    column: x => x.LinkId,
                    principalTable: "Links",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Clicks_Templates_TemplateId",
                    column: x => x.TemplateId,
                    principalTable: "Templates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AccountRoles_RoleId",
            table: "AccountRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_EmailAddress",
            table: "Accounts",
            column: "EmailAddress",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_Uid",
            table: "Accounts",
            column: "Uid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AccountTemplates_TemplateId",
            table: "AccountTemplates",
            column: "TemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_Campaigns_CreatedById",
            table: "Campaigns",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Campaigns_ModifiedById",
            table: "Campaigns",
            column: "ModifiedById");

        migrationBuilder.CreateIndex(
            name: "IX_Campaigns_Name",
            table: "Campaigns",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clicks_AccountId",
            table: "Clicks",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Clicks_LinkId",
            table: "Clicks",
            column: "LinkId");

        migrationBuilder.CreateIndex(
            name: "IX_Clicks_TemplateId",
            table: "Clicks",
            column: "TemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_Links_CampaignId",
            table: "Links",
            column: "CampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_Links_CreatedById",
            table: "Links",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Links_ModifiedById",
            table: "Links",
            column: "ModifiedById");

        migrationBuilder.CreateIndex(
            name: "IX_Roles_Name",
            table: "Roles",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Templates_CampaignId",
            table: "Templates",
            column: "CampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_Templates_CreatedById",
            table: "Templates",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Templates_ModifiedById",
            table: "Templates",
            column: "ModifiedById");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccountRoles");

        migrationBuilder.DropTable(
            name: "AccountTemplates");

        migrationBuilder.DropTable(
            name: "Clicks");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "Links");

        migrationBuilder.DropTable(
            name: "Templates");

        migrationBuilder.DropTable(
            name: "Campaigns");

        migrationBuilder.DropTable(
            name: "Accounts");
    }
}
