using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RoleDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Roles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Tüm modüllerde tam yetkilidir. Rolleri ve kullanıcı yetkilerini yalnızca Admin düzenler.");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Personelin izin, masraf, avans ve taleplerini görüp karara bağlar. Tüm tarama verilerini, kullanıcıları, ürünleri, belediyeleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir; panel toplamlarını görür. Kendi taleplerini ve destek kayıtlarını oluşturur.");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Kullanıcıları ve kişisel bilgilerini, ürünleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir. Personelin izin ve taleplerini karara bağlar, izin tablosunu görür. Kendi taleplerini ve destek kayıtlarını oluşturur.");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Personelin masraf ve avanslarını görüp karara bağlar, izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "Tüm tarama verilerini görüp düzenler, yeni kayıt ekler. Personel izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Roles");
        }
    }
}
