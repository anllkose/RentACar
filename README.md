# RentACar

ASP.NET Core MVC, Entity Framework Core ve ASP.NET Identity kullanılarak geliştirilen rol tabanlı araç kiralama ve rezervasyon yönetim sistemi.

## Özellikler

- Araç listeleme, ekleme, güncelleme ve silme
- Filo ekranında kategori bazlı araç görüntüleme
- Araç fotoğraflarını dosya seçerek yükleme ve veritabanında saklama
- Kullanıcı tarafında rezervasyon oluşturma, güncelleme ve iptal etme
- Admin tarafında rezervasyon onaylama ve reddetme
- Reddedilen rezervasyonlar için red nedeni yazma ve kullanıcıya gösterme
- Onaylanan rezervasyonlarda admin-kullanıcı mesajlaşması
- Admin paneli ve kullanıcı yönetimi ekranı
- `Kullanici`, `Admin` ve `Yonetici` rollerine göre yetkilendirme
- Araç tarih çakışma kontrolü
- Aynı kullanıcının aynı tarih aralığında ikinci aktif rezervasyon oluşturmasını engelleme

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server LocalDB
- ASP.NET Identity
- Bootstrap
- HTML / CSS / JavaScript

## Roller

### Kullanıcı

- Filo ekranını görüntüler
- Rezervasyon oluşturur
- Kendi rezervasyonlarını listeler
- Beklemede durumundaki rezervasyonunu günceller veya iptal eder
- Onaylanan rezervasyonlarda admin ile mesajlaşır

### Admin

- Tüm rezervasyonları görüntüler
- Kullanıcı adına göre rezervasyon filtreler
- Rezervasyonları onaylar veya reddeder
- Araçları yönetir

### Yönetici

- Kullanıcılara `Admin` ve `Yonetici` rolleri verir veya kaldırır

## Veritabanı Yapısı

Uygulamaya özel ana tablolar:

- `Cars`
- `Reservations`
- `ReservationMessages`
- `CarCategoryLookups`
- `ReservationStatusLookups`

Identity tabloları:

- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserRoles`
- `AspNetUserClaims`
- `AspNetRoleClaims`
- `AspNetUserLogins`
- `AspNetUserTokens`

## Proje Yapısı

```text
RentACar.sln
RentACar/
  Controllers/
  Data/
  Infrastructure/
  Models/
  ViewModels/
  Views/
  wwwroot/
docs/
tools/
```

## Kurulum

### Gereksinimler

- .NET 8 SDK
- SQL Server LocalDB
- Visual Studio 2022 veya uyumlu bir IDE

### Çalıştırma

```powershell
cd C:\Users\Piech\source\repos\RentACar\RentACar
dotnet build
dotnet run
```

Bağlantı cümlesi [appsettings.json](C:\Users\Piech\source\repos\RentACar\RentACar\appsettings.json) içinde tutulur ve uygulama başlangıcında [Program.cs](C:\Users\Piech\source\repos\RentACar\RentACar\Program.cs) üzerinden `ApplicationDbContext` ile bağlanır.

## Veritabanı Bağlantısı

- Connection string: [appsettings.json](C:\Users\Piech\source\repos\RentACar\RentACar\appsettings.json)
- Uygulamaya bağlama: [Program.cs](C:\Users\Piech\source\repos\RentACar\RentACar\Program.cs)
- Tablolar ve ilişkiler: [ApplicationDbContext.cs](C:\Users\Piech\source\repos\RentACar\RentACar\Data\ApplicationDbContext.cs)

## İş Kuralları

- Aynı araç aynı tarih aralığında iki kez rezerve edilemez.
- Aynı kullanıcı aynı tarih aralığında yalnızca bir aktif rezervasyon oluşturabilir.
- Kullanıcı yalnızca `Beklemede` durumundaki rezervasyonunu iptal edebilir.
- Kullanıcı `Onaylandı` durumundaki rezervasyonu iptal edemez.
- `Reddedildi` durumundaki rezervasyonlarda red nedeni kullanıcıya gösterilir.
- Mesajlaşma yalnızca `Onaylandı` durumundaki rezervasyonlarda açılır.

## Dokümantasyon

- Proje raporu: [ProjeRaporu.md](C:\Users\Piech\source\repos\RentACar\docs\ProjeRaporu.md)
- Sunum metni: [SunumMetni.md](C:\Users\Piech\source\repos\RentACar\docs\SunumMetni.md)

## Notlar

- Geliştirme sırasında Git için kök dizinde [`.gitignore`](C:\Users\Piech\source\repos\RentACar\.gitignore) eklendi.
- Fotoğraflar veritabanında tutulur; eski dosya tabanlı yapıdan geçiş desteği kod içinde korunmuştur.
