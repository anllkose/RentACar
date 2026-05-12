# Dinamik Araç Kiralama Sistemi Proje Raporu

## 1. Proje Adı
Dinamik Araç Kiralama Sistemi (RentACar)

## 2. Proje Amacı
Bu projenin amacı, araç kiralama süreçlerini dijital ortama taşıyan, kullanıcı ve yönetim tarafını ayrı yetkilerle yöneten bir ASP.NET Core MVC uygulaması geliştirmektir. Sistem üzerinden kullanıcılar araçları inceleyebilir, uygun tarihler için rezervasyon oluşturabilir ve rezervasyon durumlarını takip edebilir. Yönetim tarafı ise araç filosunu, rezervasyonları ve kullanıcı rollerini kontrol edebilir.

## 3. Proje Kapsamı
Proje, verilen ödev gereksinimlerine uygun olarak aşağıdaki temel işlemleri içermektedir:

- Araç listeleme
- Araç ekleme
- Araç güncelleme
- Araç silme
- Rezervasyon oluşturma
- Rezervasyon güncelleme
- Rezervasyon silme
- Kullanıcı ve rol yönetimi
- Veritabanı bağlantılı işlem yapısı

## 4. Kullanılan Teknolojiler
- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server LocalDB
- HTML
- CSS
- Bootstrap
- Identity yapısı ile kullanıcı doğrulama ve rol yönetimi

## 5. Sistem Mimarisi
Uygulama MVC mimarisi ile geliştirilmiştir.

- Model katmanı:
  Araç, rezervasyon, kullanıcı ve mesajlaşma verilerini temsil eder.
- View katmanı:
  Kullanıcının gördüğü arayüz ekranlarını içerir.
- Controller katmanı:
  Kullanıcıdan gelen istekleri işler, veritabanı ile iletişim kurar ve uygun ekranı döndürür.

Bu yapı sayesinde kod okunabilirliği, bakım kolaylığı ve modüler geliştirme sağlanmıştır.

## 6. Veritabanı Yapısı
Projede veritabanı bağlantısı Entity Framework Core ile kurulmuştur. Başlıca tablolar şunlardır:

- Cars:
  Araç bilgilerini tutar.
- Reservations:
  Rezervasyon kayıtlarını tutar.
- ReservationMessages:
  Onaylanmış rezervasyonlar için kullanıcı ve admin mesajlaşmalarını tutar.
- AspNetUsers:
  Kullanıcı hesaplarını tutar.
- AspNetRoles:
  Roller tablosudur.
- AspNetUserRoles:
  Kullanıcı ile rol ilişkisini tutar.

Araç fotoğrafları veritabanında `FotoVerisi` ve `FotoIcerikTuru` alanlarında saklanmaktadır.

## 7. Roller ve Yetkiler
Projede üç temel rol bulunmaktadır:

### 7.1 Kullanıcı
- Sisteme kayıt olabilir
- Giriş yapabilir
- Filo ekranını görüntüleyebilir
- Rezervasyon oluşturabilir
- Kendi rezervasyonlarını görebilir
- Onaylanmış rezervasyonlarda admin ile mesajlaşabilir

### 7.2 Admin
- Araç ekleyebilir, güncelleyebilir ve silebilir
- Tüm rezervasyonları görebilir
- Rezervasyon durumlarını onaylayabilir veya reddedebilir
- Rezervasyonları soft delete mantığı ile silebilir

### 7.3 Yönetici
- Kullanıcılara rol atayabilir
- Admin ve yönetici rolü verebilir veya kaldırabilir
- Kullanıcı yönetimi ekranına erişebilir

## 8. Temel İş Kuralları
Projede sadece temel CRUD işlemleri değil, iş kuralları da uygulanmıştır.

### 8.1 Tarih Çakışma Kontrolü
Aynı araç için aynı tarih aralığında ikinci bir aktif rezervasyon oluşturulamaz. Böylece rezervasyon çakışmaları engellenir.

### 8.2 Onaylı Rezervasyonda Düzenleme Kısıtı
Rezervasyon onaylandıktan sonra kullanıcı tarafından güncellenemez. Bu aşamadan sonra iletişim mesajlaşma alanı üzerinden yürütülür.

### 8.3 Soft Delete Yapısı
Admin rezervasyonu sildiğinde kayıt veritabanından tamamen kaldırılmaz. Kayıt soft delete mantığıyla işaretlenir ve normal listelerde görünmez.

### 8.4 Fotoğraf Yönetimi
Araç ekleme ve güncelleme ekranlarında fotoğraf dosyası seçilebilir. Yüklenen dosya veritabanına kaydedilir ve filo ekranında gösterilir.

## 9. Uygulama Ekranları
Projede bulunan başlıca ekranlar şunlardır:

- Anasayfa
- Filo ekranı
- Araç detay ekranı
- Rezervasyon oluşturma ekranı
- Rezervasyon listesi
- Rezervasyon detay ve mesajlaşma ekranı
- Admin paneli
- Kullanıcı yönetimi ekranı
- Giriş ve kayıt ekranları

## 10. Projede Gerçekleştirilen Öne Çıkan Özellikler
- Filo ekranından seçilen aracın rezervasyon formunda otomatik seçili gelmesi
- Adminin tüm rezervasyonları görüntüleyebilmesi
- Kullanıcıların yalnızca kendi rezervasyon detaylarına erişebilmesi
- Yönetici rolü ile rol atama işlemlerinin ayrıştırılması
- Türkçe hata mesajlarının merkezi yapıdan yönetilmesi
- Fotoğrafların veritabanında tutulması

## 11. Karşılaşılan Problemler ve Çözümler
Proje geliştirme sürecinde bazı teknik sorunlarla karşılaşılmıştır.

- Veritabanı bağlantı ve şema uyumsuzlukları:
  Gerekli yapı düzenlenerek SQL Server tabanlı kullanım korunmuştur.
- Tarih alanlarında saat bilgisinin görünmesi:
  Tarihler sadece gün bazlı kullanılacak şekilde düzenlenmiştir.
- Fiyat alanında sayı doğrulama hatası:
  Kültür ayarları Türkçe olacak şekilde düzeltilmiştir.
- Fotoğraf yönetiminde dosya yolu karışıklığı:
  Fotoğraflar doğrudan veritabanına alınarak çözüm sağlanmıştır.

## 12. Sonuç
Bu proje ile araç kiralama sistemine ait temel işlevler başarılı şekilde dijital ortama aktarılmıştır. Uygulama, MVC mimarisi, rol tabanlı yetkilendirme, veritabanı bağlantısı ve iş kuralları ile birlikte gerçek bir sistem mantığında geliştirilmiştir. Kullanıcı ve yönetici taraflarının ayrılmış olması, rezervasyon çakışma kontrolü ve admin-kullanıcı mesajlaşması projeyi daha işlevsel hale getirmiştir.

## 13. Geliştirmeye Açık Alanlar
İleride projeye şu özellikler eklenebilir:

- Gelişmiş arama ve filtreleme
- Sayfalama
- Finansal raporlama
- İstatistik grafik ekranları
- E-posta bilgilendirme sistemi
- Kullanıcı profil ve şifre yenileme ekranları

## 14. Genel Değerlendirme
Proje, verilen ödev gereksinimlerini karşılayan, veritabanı destekli ve rol yönetimine sahip bir web uygulaması olarak tamamlanmıştır. Sistem hem teknik hem de işlevsel açıdan teslim edilebilir seviyeye getirilmiştir.
