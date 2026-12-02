using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AdvanceSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdvanceSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LastRequestDay = table.Column<byte>(type: "tinyint", nullable: false),
                    MaxSalaryPercent = table.Column<byte>(type: "tinyint", nullable: false),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvanceSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdvanceSettings_Users_UpdateUserId",
                        column: x => x.UpdateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "AdvanceSettings",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "LastRequestDay", "MaxSalaryPercent", "UpdateUserId", "UpdatedDate" },
                values: new object[] { 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, (byte)15, (byte)30, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AdvanceSettings_UpdateUserId",
                table: "AdvanceSettings",
                column: "UpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvanceSettings");
        }
    }
}
