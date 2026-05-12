using RentACar.Models;

namespace RentACar.ViewModels
{
    // Yönetim panelinde gösterilen metrik ve listeleri taşır.
    public class AdminDashboardViewModel
    {
        // Sistemdeki toplam araç sayısı.
        public int ToplamArac { get; set; }
        // Müsait durumda olan araç sayısı.
        public int MusaitArac { get; set; }
        // Pasif (müsait olmayan) araç sayısı.
        public int PasifArac { get; set; }
        // Sistemdeki toplam rezervasyon sayısı.
        public int ToplamRezervasyon { get; set; }
        // Beklemede olan rezervasyon sayısı.
        public int BekleyenRezervasyon { get; set; }
        // Onaylanmış rezervasyon sayısı.
        public int OnaylananRezervasyon { get; set; }
        // Toplam kullanıcı sayısı.
        public int ToplamKullanici { get; set; }
        // Admin rolündeki kullanıcı sayısı.
        public int AdminSayisi { get; set; }
        // Yönetici rolündeki kullanıcı sayısı.
        public int YoneticiSayisi { get; set; }
        // Araçların günlük fiyat ortalaması.
        public decimal OrtalamaGunlukFiyat { get; set; }
        // Bekleyen rezervasyonların listesi.
        public List<Reservation> BekleyenRezervasyonlar { get; set; } = new();
        // Son rezervasyon kayıtları.
        public List<Reservation> SonRezervasyonlar { get; set; } = new();
        // Son eklenen kullanıcılar.
        public List<ApplicationUser> SonKullanicilar { get; set; } = new();
        // Müsaitlik baskısı yüksek araçlar.
        public List<Car> DusukMusaitliktekiAraclar { get; set; } = new();
        // Rol yönetimi için kullanıcı satırları.
        public List<AdminUserListItemViewModel> Kullanicilar { get; set; } = new();
    }
}
