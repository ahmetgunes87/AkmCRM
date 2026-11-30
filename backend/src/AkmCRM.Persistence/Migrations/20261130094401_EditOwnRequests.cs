using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EditOwnRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 65, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyPermits.Update", null },
                    { 66, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyCosts.Update", null },
                    { 67, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyAdvances.Update", null },
                    { 68, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyDemands.Update", null }
                });

            // Kendi taleplerini ekleyebilen roller düzenleyebilir; ekleme yetkisi kişisel olarak kaldırılmış kullanıcılar düzenleyemez.
            migrationBuilder.Sql(
                """
                INSERT INTO RoleOperationClaims (RoleId, OperationClaimId, CreatedDate)
                SELECT rc.RoleId, n.Id, SYSDATETIME()
                FROM RoleOperationClaims rc
                JOIN OperationClaims c ON c.Id = rc.OperationClaimId AND c.Name IN ('MyPermits.Create', 'MyCosts.Create', 'MyAdvances.Create', 'MyDemands.Create')
                JOIN OperationClaims n ON n.Name = REPLACE(c.Name, '.Create', '.Update')
                WHERE rc.DeletedDate IS NULL AND NOT EXISTS (SELECT 1 FROM RoleOperationClaims x WHERE x.RoleId = rc.RoleId AND x.OperationClaimId = n.Id);

                INSERT INTO UserOperationClaims (UserId, OperationClaimId, IsGranted, CreatedDate)
                SELECT uc.UserId, n.Id, uc.IsGranted, SYSDATETIME()
                FROM UserOperationClaims uc
                JOIN OperationClaims c ON c.Id = uc.OperationClaimId AND c.Name IN ('MyPermits.Create', 'MyCosts.Create', 'MyAdvances.Create', 'MyDemands.Create')
                JOIN OperationClaims n ON n.Name = REPLACE(c.Name, '.Create', '.Update')
                WHERE uc.DeletedDate IS NULL AND NOT EXISTS (SELECT 1 FROM UserOperationClaims x WHERE x.UserId = uc.UserId AND x.OperationClaimId = n.Id);
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM RoleOperationClaims WHERE OperationClaimId BETWEEN 65 AND 68; DELETE FROM UserOperationClaims WHERE OperationClaimId BETWEEN 65 AND 68;");

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 68);
        }
    }
}
