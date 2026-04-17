using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMT.Web.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class ConvertRecipientsToSnapshot : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccountTemplates");

        migrationBuilder.CreateTable(
            name: "Recipient",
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
                Suborganization = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                Division = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                JobTitle = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                EmailAddress = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recipient", x => x.RowId);
                table.UniqueConstraint("AK_Recipient_Id", x => x.Id);
                table.ForeignKey(
                    name: "FK_Recipient_Templates_TemplateId",
                    column: x => x.TemplateId,
                    principalTable: "Templates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Recipient_TemplateId",
            table: "Recipient",
            column: "TemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_Recipient_TemplateId_EmailAddress",
            table: "Recipient",
            columns: new[] { "TemplateId", "EmailAddress" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Recipient_Uid",
            table: "Recipient",
            column: "Uid");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Recipient");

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

        migrationBuilder.CreateIndex(
            name: "IX_AccountTemplates_TemplateId",
            table: "AccountTemplates",
            column: "TemplateId");
    }
}
