using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PersonnelDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonnelDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DocumentType = table.Column<byte>(type: "tinyint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OriginalName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "date", nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateUserId = table.Column<int>(type: "int", nullable: false),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonnelDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonnelDocuments_Users_CreateUserId",
                        column: x => x.CreateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonnelDocuments_Users_UpdateUserId",
                        column: x => x.UpdateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonnelDocuments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 73, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelFiles.Read", null },
                    { 74, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelFiles.Create", null },
                    { 75, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelFiles.Update", null },
                    { 76, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelFiles.Delete", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonnelDocuments_CreateUserId",
                table: "PersonnelDocuments",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonnelDocuments_ExpirationDate",
                table: "PersonnelDocuments",
                column: "ExpirationDate",
                filter: "[DeletedDate] IS NULL AND [ExpirationDate] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonnelDocuments_UpdateUserId",
                table: "PersonnelDocuments",
                column: "UpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonnelDocuments_UserId_DocumentType",
                table: "PersonnelDocuments",
                columns: new[] { "UserId", "DocumentType" },
                filter: "[DeletedDate] IS NULL");

            // Yönetici (2) ve İnsan Kaynakları (4) rollerine okuma, ekleme ve güncelleme; silme yalnızca Admin'de kalır. Admin ekrandan değiştirebilir.
            migrationBuilder.Sql(
                """
                INSERT INTO RoleOperationClaims (RoleId, OperationClaimId, CreatedDate)
                SELECT r.Id, c.Id, SYSDATETIME()
                FROM Roles r CROSS JOIN OperationClaims c
                WHERE r.Id IN (2, 4) AND r.DeletedDate IS NULL AND c.Id IN (73, 74, 75)
                    AND NOT EXISTS (SELECT 1 FROM RoleOperationClaims x WHERE x.RoleId = r.Id AND x.OperationClaimId = c.Id)
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM RoleOperationClaims WHERE OperationClaimId BETWEEN 73 AND 76; DELETE FROM UserOperationClaims WHERE OperationClaimId BETWEEN 73 AND 76;");

            migrationBuilder.DropTable(
                name: "PersonnelDocuments");

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 76);
        }
    }
}
