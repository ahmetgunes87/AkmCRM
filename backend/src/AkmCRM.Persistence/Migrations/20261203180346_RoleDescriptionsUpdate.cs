using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkmCRM.Persistence.Migrations
{
    /// <summary>
    /// Rol açıklamaları son modüllere (özlük dosyaları, anketler, avans kuralı vb.) göre güncellenir.
    /// Yalnızca açıklaması hâlâ önceki varsayılan olan roller değişir; ekrandan elle yazılmış açıklamaya dokunulmaz.
    /// </summary>
    public partial class RoleDescriptionsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tüm modüllerde tam yetkilidir. Rolleri, kullanıcı yetkilerini ve avans kuralını (son talep günü, maaş oranı) yalnızca Admin düzenler.'"
                    + " WHERE Id = 1 AND Description = " + "N'Tüm modüllerde tam yetkilidir. Rolleri ve kullanıcı yetkilerini yalnızca Admin düzenler.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Personelin izin, masraf, avans ve ürün taleplerini karara bağlar. Tarama verilerini, kullanıcıları, özlük dosyalarını, ürünleri, belediyeleri, duyuruları, anketleri (oy ayrıntıları dahil), ayın elemanlarını ve tahsilat verilerini yönetir; panel toplamlarını ve tüm destek kayıtlarını görür.'"
                    + " WHERE Id = 2 AND Description = " + "N'Personelin izin, masraf, avans ve taleplerini görüp karara bağlar. Tüm tarama verilerini, kullanıcıları, ürünleri, belediyeleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir; panel toplamlarını görür. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur, anketlere oy verir.'"
                    + " WHERE Id = 3 AND Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Kullanıcıları, kişisel bilgilerini ve özlük dosyalarını, ürünleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir. Personelin izin ve ürün taleplerini karara bağlar, izin tablosunu görür. Kendi taleplerini ve destek kayıtlarını oluşturur, anketlere oy verir.'"
                    + " WHERE Id = 4 AND Description = " + "N'Kullanıcıları ve kişisel bilgilerini, ürünleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir. Personelin izin ve taleplerini karara bağlar, izin tablosunu görür. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur, anketlere oy verir.'"
                    + " WHERE Id = 5 AND Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Personelin masraf ve avanslarını karara bağlar, izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur, anketlere oy verir.'"
                    + " WHERE Id = 6 AND Description = " + "N'Personelin masraf ve avanslarını görüp karara bağlar, izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tüm tarama verilerini görüp düzenler, yeni kayıt ekler. Personel izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur, anketlere oy verir.'"
                    + " WHERE Id = 7 AND Description = " + "N'Tüm tarama verilerini görüp düzenler, yeni kayıt ekler. Personel izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tüm modüllerde tam yetkilidir. Rolleri ve kullanıcı yetkilerini yalnızca Admin düzenler.'"
                    + " WHERE Id = 1 AND Description = " + "N'Tüm modüllerde tam yetkilidir. Rolleri, kullanıcı yetkilerini ve avans kuralını (son talep günü, maaş oranı) yalnızca Admin düzenler.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Personelin izin, masraf, avans ve taleplerini görüp karara bağlar. Tüm tarama verilerini, kullanıcıları, ürünleri, belediyeleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir; panel toplamlarını görür. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
                    + " WHERE Id = 2 AND Description = " + "N'Personelin izin, masraf, avans ve ürün taleplerini karara bağlar. Tarama verilerini, kullanıcıları, özlük dosyalarını, ürünleri, belediyeleri, duyuruları, anketleri (oy ayrıntıları dahil), ayın elemanlarını ve tahsilat verilerini yönetir; panel toplamlarını ve tüm destek kayıtlarını görür.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.'"
                    + " WHERE Id = 3 AND Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur, anketlere oy verir.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Kullanıcıları ve kişisel bilgilerini, ürünleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir. Personelin izin ve taleplerini karara bağlar, izin tablosunu görür. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
                    + " WHERE Id = 4 AND Description = " + "N'Kullanıcıları, kişisel bilgilerini ve özlük dosyalarını, ürünleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir. Personelin izin ve ürün taleplerini karara bağlar, izin tablosunu görür. Kendi taleplerini ve destek kayıtlarını oluşturur, anketlere oy verir.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.'"
                    + " WHERE Id = 5 AND Description = " + "N'Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur, anketlere oy verir.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Personelin masraf ve avanslarını görüp karara bağlar, izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
                    + " WHERE Id = 6 AND Description = " + "N'Personelin masraf ve avanslarını karara bağlar, izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur, anketlere oy verir.'"
            );
            migrationBuilder.Sql(
                "UPDATE Roles SET Description = " + "N'Tüm tarama verilerini görüp düzenler, yeni kayıt ekler. Personel izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.'"
                    + " WHERE Id = 7 AND Description = " + "N'Tüm tarama verilerini görüp düzenler, yeni kayıt ekler. Personel izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur, anketlere oy verir.'"
            );
        }
    }
}
