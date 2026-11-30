using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAndDeletePermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 60, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "EmployeesOfTheMonth.Update", null },
                    { 61, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "CollectionDatas.Update", null },
                    { 62, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Products.Delete", null },
                    { 63, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Users.Delete", null },
                    { 64, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AuditLogs.Delete", null }
                });

            // Düzenleme yetkisi, bu modüllerde zaten ekleme yetkisi olan rol şablonlarına verilir.
            // Ekleme yetkisi kişisel olarak kaldırılmış kullanıcılarda düzenleme de kaldırılmış sayılır.
            // Yeni silme yetkileri hiçbir role verilmez; Admin dışındakilere Admin açıkça tanımlar.
            migrationBuilder.Sql(
                """
                INSERT INTO RoleOperationClaims (RoleId, OperationClaimId, CreatedDate)
                SELECT rc.RoleId, n.Id, SYSDATETIME()
                FROM RoleOperationClaims rc
                JOIN OperationClaims c ON c.Id = rc.OperationClaimId AND c.Name IN ('EmployeesOfTheMonth.Create', 'CollectionDatas.Create')
                JOIN OperationClaims n ON n.Name = REPLACE(c.Name, '.Create', '.Update')
                WHERE rc.DeletedDate IS NULL AND NOT EXISTS (SELECT 1 FROM RoleOperationClaims x WHERE x.RoleId = rc.RoleId AND x.OperationClaimId = n.Id);

                INSERT INTO UserOperationClaims (UserId, OperationClaimId, IsGranted, CreatedDate)
                SELECT uc.UserId, n.Id, 0, SYSDATETIME()
                FROM UserOperationClaims uc
                JOIN OperationClaims c ON c.Id = uc.OperationClaimId AND c.Name IN ('EmployeesOfTheMonth.Create', 'CollectionDatas.Create')
                JOIN OperationClaims n ON n.Name = REPLACE(c.Name, '.Create', '.Update')
                WHERE uc.DeletedDate IS NULL AND uc.IsGranted = 0 AND NOT EXISTS (SELECT 1 FROM UserOperationClaims x WHERE x.UserId = uc.UserId AND x.OperationClaimId = n.Id);
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM RoleOperationClaims WHERE OperationClaimId BETWEEN 60 AND 64; DELETE FROM UserOperationClaims WHERE OperationClaimId BETWEEN 60 AND 64;");

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 64);
        }
    }
}
