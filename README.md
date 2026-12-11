# AKM CRM

| Klasör | İçerik |
|---|---|
| `backend/` | .NET 10 Web API, [nArchitecture.Core](https://github.com/kodlamaio-projects/nArchitecture.Core) 2.0 |
| `frontend/` | React 19, TypeScript, Vite, Tailwind CSS |

## Gereksinimler

- .NET 10 SDK
- Node.js 22 veya üzeri
- SQL Server (mevcut `DC_AkmCRM` veritabanı)

## İlk kurulum

- **Mevcut veritabanı:** Yedek alın ve `backend/database/upgrade_legacy_to_narchitecture.sql` betiğini bir kez çalıştırın. Araç ve bildirim tablolarını siler, parolaları hash'ler, tabloları nArchitecture düzenine çevirir. Geri alınamaz; eski uygulama bu veritabanıyla artık çalışmaz.
- Ardından `dotnet ef database update` ile sonraki migration'ları uygulayın ve hassas alanları `dotnet run --project src/AkmCRM.WebApi -- encrypt-data` ile şifreleyin.
- **Boş veritabanı:** `cd backend; dotnet tool restore; dotnet ef database update -p src/AkmCRM.Persistence` (bağlantı: `AKMCRM_EF_CONNECTION` ortam değişkeni).

## Geliştirme

Tek komutla: `.\baslat.ps1` (durdurmak için `-Durdur`, oturum açılınca otomatik başlatmak için `-Kaydet`, iptal için `-Kaldir`). Adres: http://localhost:5173

```powershell
# API: http://localhost:5080/swagger
cd backend
dotnet run --project src/AkmCRM.WebApi

# Arayüz: http://localhost:5173
cd frontend
npm install
npm run dev
```

Bağlantı dizesi, SMTP bilgileri ve şifreleme anahtarı git'e girmesin diye `appsettings` dosyalarında değil, `dotnet user-secrets` içinde tutulur (Windows'ta `%APPDATA%\Microsoft\UserSecrets\akmcrm-webapi\secrets.json`). İlk kurulumda:

```powershell
cd backend/src/AkmCRM.WebApi
dotnet user-secrets set "ConnectionStrings:AkmCRM" "Data Source=.\SQLEXPRESS;Database=DC_AkmCRM;Integrated Security=True;TrustServerCertificate=True"
dotnet user-secrets set "MailSettings:Server" "smtp.ornek.com"   # ayrıca SenderEmail, UserName, Password
dotnet user-secrets list   # kontrol
```

Ayarlar API açılırken okunur; değiştirdikten sonra API'yi yeniden başlatın (`.\baslat.ps1 -ApiDurdur`, ardından yeniden başlatın). Geliştirmede yüklenen dosyalar `backend/uploads` klasöründe tutulur; bu klasör git dışındadır.

Testler: `cd backend; dotnet test`

## Yetkiler

Her modülün okuma, ekleme, güncelleme ve silme işlemi ayrı bir `OperationClaim`'dir (ör. `PersonnelCosts.Update`). Roller standart şablondur; kullanıcıya şablondan farklı yetki verilebilir. Rol ve yetkileri yalnızca Admin değiştirir ve değişiklik hemen etkili olur.

Yeni modül eklemek için `PermissionCatalog` listesinin **sonuna** ekleyin, `XOperationClaims` sabitlerini tanımlayın ve `dotnet ef migrations add` çalıştırın.

## Yayına alma

`master`'a her gönderimde GitHub Actions (`.github/workflows/deploy.yml`) testleri çalıştırır, arayüzü ve API'yi derler ve çalışır paketi `deploy` branch'ine yazar. Paket self-contained (win-x64) olduğu için sunucuda .NET kurulu olması gerekmez; IIS'te ASP.NET Core Module bulunmalıdır. Plesk Git bu branch'i site klasörüne çeker. Veritabanı otomatik güncellenmez: her çalıştırmanın "migrate-sql" çıktısındaki betik yalnızca eksik migration'ları uygular, yedek aldıktan sonra çalıştırın.

### Plesk'te dağıtım rutini

Uygulama IIS'te çalışırken `.exe`/`.dll` dosyalarını kilitler; Plesk bu durumda dosyaları güncelleyemez (hata vermeden eski sürüm kalır). Her dağıtımda:

1. Yeni sürüm veritabanı değişikliği içeriyorsa önce veritabanını yedekleyin ve GitHub → Actions → son çalıştırma → Artifacts → `migrate-sql` betiğini çalıştırın.
2. Sitenin kökünde (web.config'in yanında) `_app_offline.htm` dosyasının adını `app_offline.htm` yapın. IIS uygulamayı durdurur, kullanıcılar bakım sayfasını görür.
3. Plesk → Git → **Pull now**, ardından **Deploy now**.
4. Dosyanın adını yeniden `_app_offline.htm` yapın; uygulama açılır.
5. Kontrol: Dosya Yöneticisi'nde `AkmCRM.WebApi.dll` dosyasının tarihi dağıtım saatini göstermeli.

Bakım sayfası depoda [`deploy/app_offline.htm`](deploy/app_offline.htm) olarak durur (yayın paketine girmez); sunucuya bir kez yüklenir. Kendi içinde bağımsızdır, 30 saniyede bir sayfayı yeniler.

Sunucuda bir kez yapılanlar:

- `web.config` WebDAV'ı kapatır; açık kalırsa IIS, PUT/DELETE isteklerini (güncelleme, silme) 405 ile reddeder. Plesk'te sitenin ASP.NET ayarları değiştirilirse bu satırların durduğunu kontrol edin.
- Gizli ayarlar sitenin kökündeki `appsettings.Production.json` dosyasındadır (git dışı, dağıtımda değişmez).
- Yüklenen dosyalar sitenin kökündeki `uploads` klasöründedir; `wwwroot` içine konmamalıdır (orada giriş yapmadan indirilebilir). Uygulama havuzu kullanıcısının bu klasöre yazma izni olmalıdır.

Elle derlemek için:

```powershell
cd frontend; npm ci; npm run build
cd ../backend; dotnet publish src/AkmCRM.WebApi -c Release -o ../publish
Copy-Item ../frontend/dist ../publish/wwwroot -Recurse
```

Arayüz ve API aynı adresten sunulur. user-secrets yalnızca geliştirmede okunur; sunucuda aşağıdaki ayarlar ortam değişkeni ya da `appsettings.Production.json` ile verilmelidir (değişken adlarındaki `__`, JSON'da iç içe nesnedir). Bu değerleri depodaki `appsettings.json` dosyasına yazmayın:

| Değişken | Açıklama |
|---|---|
| `ConnectionStrings__AkmCRM` | SQL Server bağlantı dizesi |
| `TokenOptions__SecurityKey` | En az 64 karakterlik rastgele anahtar |
| `Encryption__Key` | 32 baytlık base64 şifreleme anahtarı. **Kaybedilirse TC, IBAN, maaş ve doğrulama anahtarları geri getirilemez**; yedeklerden ayrı saklayın. Geliştirmede `dotnet user-secrets` içindedir. |
| `App__Url` | Şifre sıfırlama e-postasındaki bağlantının adresi |
| `MailSettings__Server`, `__Port`, `__SenderEmail`, `__UserName`, `__Password` | SMTP; yalnızca şifre sıfırlama e-postaları için kullanılır (diğer bildirimler uygulama içidir). Boşsa e-posta gönderilmez |
| `LogArchive__KeepDays` | Logların arşivlenmeden tutulacağı gün (varsayılan 365, 0 kapalı) |
| `FileStorage__Root` | Yüklenen dosyaların klasörü (canlıdaki eski `Content/images` içeriği buraya taşınmalı) |

## Yedekleme

`backend/database/backup.ps1` doğrulanmış yedek alır ve 14 günden eski kendi yedeklerini siler. `-Register` günlük Windows görevi oluşturur, `-Unregister` kaldırır. Yedekler aynı disktedir; ayrıca başka bir ortama kopyalayın.

## Mimari

İstekler `Controller → Mediator → nArchitecture pipeline → Handler → Repository` yolunu izler. Yetki (`ISecuredRequest`), doğrulama, önbellek ve transaction pipeline davranışlarıyla uygulanır; iş kuralları `*BusinessRules` sınıflarındadır. Özellikler `Features/X/{Commands,Queries,Rules,Dtos,Constants}` düzenindedir.

Tarihler veritabanında Türkiye saatiyle tutulur (`Clock`). Silmeler nArchitecture soft delete ile yapılır (`DeletedDate`).
