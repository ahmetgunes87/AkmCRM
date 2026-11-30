using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Municipalities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Municipality",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TownId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipality", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Municipality_Towns_TownId",
                        column: x => x.TownId,
                        principalTable: "Towns",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 69, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Municipalities.Read", null },
                    { 70, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Municipalities.Create", null },
                    { 71, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Municipalities.Update", null },
                    { 72, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Municipalities.Delete", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Municipality_TownId",
                table: "Municipality",
                column: "TownId",
                unique: true,
                filter: "[DeletedDate] IS NULL");

            // Önceden koddaki Municipality enum'unda duran liste; "iptal" işaretliler pasif aktarılır.
            migrationBuilder.Sql(
                """
                INSERT INTO Municipality (TownId, Name, Status, CreatedDate)
                SELECT v.TownId, v.Name, v.Status, SYSDATETIME()
                FROM (VALUES
                    (923, N'Adıyaman Belediyesi', 1), (925, N'Ağrı Belediyesi', 1), (80, N'Aksu Belediyesi', 1), (569, N'Altıntaş Belediyesi', 1),
                    (778, N'Araklı Belediyesi', 0), (779, N'Arsin Belediyesi', 1), (570, N'Aslanapa Belediyesi', 1), (407, N'Bahçelievler Belediyesi', 0),
                    (820, N'Bahçesaray Belediyesi', 1), (821, N'Başkale Belediyesi', 1), (24, N'Başmakçı Belediyesi', 1), (931, N'Batman Belediyesi', 1),
                    (16, N'Besni Belediyesi', 1), (780, N'Beşikdüzü Belediyesi', 1), (822, N'Çaldıran Belediyesi', 1), (781, N'Çarşıbaşı Belediyesi', 1),
                    (823, N'Çatak Belediyesi', 1), (571, N'Çavdarhisar Belediyesi', 1), (782, N'Çaykara Belediyesi', 1), (17, N'Çelikhan Belediyesi', 1),
                    (29, N'Dazkırı Belediyesi', 1), (82, N'Demre Belediyesi', 1), (41, N'Diyadin Belediyesi', 1), (586, N'Doğanşehir Belediyesi', 1),
                    (824, N'Edremit Belediyesi', 0), (43, N'Eleşkirt Belediyesi', 1), (84, N'Elmalı Belediyesi', 1), (574, N'Emet Belediyesi', 1),
                    (31, N'Emirdağ Belediyesi', 1), (825, N'Erciş Belediyesi', 0), (757, N'Ergene Belediyesi', 1), (32, N'Evciler Belediyesi', 1),
                    (345, N'Eynesil Belediyesi', 1), (575, N'Gediz Belediyesi', 1), (18, N'Gerger Belediyesi', 1), (111, N'Germencik Belediyesi', 1),
                    (826, N'Gevaş Belediyesi', 0), (19, N'Gölbaşı Belediyesi', 1), (946, N'Gümüşhane Belediyesi', 1), (827, N'Gürpınar Belediyesi', 1),
                    (183, N'Gürsu Belediyesi', 1), (877, N'Hasankeyf Belediyesi', 1), (758, N'Hayrabolu Belediyesi', 1), (785, N'Hayrat Belediyesi', 1),
                    (576, N'Hisarcık Belediyesi', 1), (245, N'Honaz Belediyesi', 1), (34, N'İhsaniye Belediyesi', 1), (457, N'Karşıyaka Belediyesi', 1),
                    (89, N'Kaş Belediyesi', 1), (353, N'Kelkit Belediyesi', 1), (90, N'Kemer Belediyesi', 1), (955, N'Kırklareli Belediyesi', 1),
                    (625, N'Kızıltepe Belediyesi', 1), (647, N'Korkut Belediyesi', 1), (354, N'Köse Belediyesi', 1), (116, N'Köşk Belediyesi', 1),
                    (94, N'Kumluca Belediyesi', 1), (355, N'Kürtün Belediyesi', 1), (958, N'Kütahya Belediyesi', 1), (787, N'Maçka Belediyesi', 0),
                    (627, N'Midyat Belediyesi', 1), (829, N'Muradiye Belediyesi', 1), (762, N'Muratlı Belediyesi', 1), (959, N'Muş Belediyesi', 1),
                    (788, N'Of Belediyesi', 1), (629, N'Ömerli Belediyesi', 1), (45, N'Patnos Belediyesi', 0), (577, N'Pazarlar Belediyesi', 1),
                    (518, N'Pınarhisar Belediyesi', 1), (21, N'Samsat Belediyesi', 1), (37, N'Sandıklı Belediyesi', 1), (630, N'Savur Belediyesi', 1),
                    (964, N'Siirt Belediyesi', 1), (578, N'Simav Belediyesi', 1), (22, N'Sincik Belediyesi', 1), (120, N'Söke Belediyesi', 1),
                    (39, N'Sultandağı Belediyesi', 1), (764, N'Süleymanpaşa Belediyesi', 1), (790, N'Sürmene Belediyesi', 1), (579, N'Şaphane Belediyesi', 1),
                    (765, N'Şarköy Belediyesi', 1), (356, N'Şiran Belediyesi', 1), (436, N'Şişli Belediyesi', 1), (40, N'Şuhut Belediyesi', 1),
                    (46, N'Taşlıçay Belediyesi', 1), (251, N'Tavas Belediyesi', 1), (357, N'Torul Belediyesi', 1), (832, N'Tuşba Belediyesi', 0),
                    (23, N'Tut Belediyesi', 1), (519, N'Vize Belediyesi', 1), (631, N'Yeşilli Belediyesi', 1)
                ) v (TownId, Name, Status)
                JOIN Towns t ON t.Id = v.TownId
                ORDER BY v.Name;
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM RoleOperationClaims WHERE OperationClaimId BETWEEN 69 AND 72; DELETE FROM UserOperationClaims WHERE OperationClaimId BETWEEN 69 AND 72;");

            migrationBuilder.DropTable(
                name: "Municipality");

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 72);
        }
    }
}
