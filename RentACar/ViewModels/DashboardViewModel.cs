using RentACar.Models;

namespace RentACar.ViewModels
{
    // Ana sayfada gösterilen kısa özet bilgileri taşır.
    public class DashboardViewModel
    {
        // Toplam araç sayısı.
        public int ToplamArac { get; set; }
        // Müsait araç sayısı.
        public int MusaitArac { get; set; }
        // Bekleyen rezervasyon sayısı.
        public int BekleyenRezervasyon { get; set; }
        // Son rezervasyon listesi.
        public List<Reservation> SonRezervasyonlar { get; set; } = new();
    }
}
