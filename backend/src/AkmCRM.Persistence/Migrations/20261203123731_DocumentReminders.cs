using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DocumentReminders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "ReminderStage",
                table: "PersonnelDocuments",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReminderStage",
                table: "PersonnelDocuments");
        }
    }
}
