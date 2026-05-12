# Dinamik Araç Kiralama Sistemi Sunum Metni

## Slayt 1: Proje Tanıtımı
Merhaba, ben bu sunumda geliştirdiğim Dinamik Araç Kiralama Sistemi projesini anlatacağım. Bu proje ASP.NET Core MVC kullanılarak geliştirildi. Projenin amacı, araç kiralama süreçlerini kullanıcı ve yönetim tarafı için dijital ve düzenli bir yapıya dönüştürmektir.

## Slayt 2: Projenin Amacı
Bu projede kullanıcıların sistem üzerinden araçları görüntüleyebilmesi, rezervasyon oluşturabilmesi ve rezervasyonlarını takip edebilmesi hedeflendi. Yönetim tarafında ise araç ekleme, araç güncelleme, rezervasyonları yönetme ve kullanıcı rolleri üzerinde işlem yapma özellikleri geliştirildi.

## Slayt 3: Kullanılan Teknolojiler
Projede ASP.NET Core MVC, C#, Entity Framework Core, SQL Server LocalDB, Bootstrap, HTML ve CSS kullanıldı. Kullanıcı giriş ve rol yönetimi için de Identity yapısı tercih edildi.

## Slayt 4: Sistem Yapısı
Uygulama MVC mimarisi ile geliştirildi. Model katmanında araç, rezervasyon, mesajlaşma ve kullanıcı verileri tutuluyor. Controller katmanı bu verileri işliyor. View katmanı ise kullanıcıya gösterilen ekranlardan oluşuyor. Bu yapı kodun daha düzenli ve yönetilebilir olmasını sağlıyor.

## Slayt 5: Kullanıcı Rolleri
Sistemde üç farklı rol bulunuyor. Birincisi kullanıcı rolü. Kullanıcılar kayıt olabilir, giriş yapabilir, araçları görüntüleyebilir ve rezervasyon oluşturabilir. İkincisi admin rolü. Admin araçları ve rezervasyonları yönetebilir. Üçüncüsü yönetici rolü. Yönetici ise kullanıcıların rollerini değiştirebilir ve rol yönetim ekranını kullanabilir.

## Slayt 6: Araç Yönetimi
Admin tarafında araç ekleme, güncelleme ve silme işlemleri yapılabiliyor. Araçlar kategori bazlı şekilde filo ekranında listeleniyor. Her araç için marka, model, plaka, günlük fiyat, açıklama ve müsaitlik bilgisi tutuluyor. Ayrıca araç fotoğrafları yüklenip veritabanında saklanıyor.

## Slayt 7: Rezervasyon Sistemi
Kullanıcılar uygun tarih aralığında rezervasyon oluşturabiliyor. Sistem aynı araç için tarih çakışmasını otomatik olarak engelliyor. Böylece iki farklı kullanıcı aynı tarih aralığında aynı aracı rezerve edemiyor. Kullanıcı kendi rezervasyonlarını görebiliyor, admin ise tüm rezervasyonları görebiliyor.

## Slayt 8: Mesajlaşma Özelliği
Rezervasyon onaylandıktan sonra kullanıcı ve admin arasında mesajlaşma alanı açılıyor. Bu özellik sayesinde rezervasyon ile ilgili iletişim sistem üzerinden yapılabiliyor. Böylece proje sadece CRUD mantığında kalmayıp daha işlevsel bir yapıya dönüşüyor.

## Slayt 9: Güvenlik ve Yetkilendirme
Projede rol bazlı yetkilendirme uygulandı. Kullanıcı yalnızca kendi rezervasyon bilgilerine erişebilir. Admin daha geniş erişime sahiptir. Yönetici ise kullanıcı rol yönetimini yapabilir. Ayrıca bazı kritik işlemler sadece yetkili rollere açılmıştır.

## Slayt 10: Veritabanı Yapısı
Projede Cars, Reservations, ReservationMessages, AspNetUsers, AspNetRoles ve AspNetUserRoles gibi tablolar yer alıyor. Veritabanı Entity Framework Core ile yönetiliyor. Araç fotoğrafları da artık veritabanında saklanıyor.

## Slayt 11: Karşılaşılan Sorunlar
Proje sırasında veritabanı bağlantı sorunları, tarih gösterim problemleri, sayı doğrulama hataları ve fotoğraf yönetimiyle ilgili bazı teknik sorunlar yaşandı. Bu sorunlar kültür ayarları, veri modeli güncellemeleri ve kontrol akışlarının düzenlenmesiyle çözüldü.

## Slayt 12: Sonuç
Sonuç olarak bu proje, verilen gereksinimleri karşılayan, veritabanı destekli, rol tabanlı ve gerçek kullanıma yakın bir araç kiralama sistemi haline getirildi. Kullanıcı tarafı, admin tarafı ve yönetici tarafı ayrı ayrı düşünülerek geliştirildi. Bu yönüyle hem teknik hem de işlevsel açıdan başarılı bir proje ortaya çıktı.

## Slayt 13: Kapanış
Sunumum burada sona eriyor. Dinlediğiniz için teşekkür ederim.
