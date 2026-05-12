using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RentACar.Infrastructure;

namespace RentACar.Models
{
    // Araç kaydının veritabanındaki ana temsilidir.
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [Display(Name = "Marka")]
        [StringLength(50, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string Marka { get; set; } = string.Empty;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [Display(Name = "Model")]
        [StringLength(50, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [Display(Name = "Plaka")]
        [StringLength(30, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string Plaka { get; set; } = string.Empty;

        [Display(Name = "Günlük Fiyat")]
        [Range(200, 50000, ErrorMessage = AppMessages.Validation.Range)]
        public decimal GunlukFiyat { get; set; }

        [Display(Name = "Müsait Mi")]
        public bool MusaitMi { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(200, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string? Aciklama { get; set; }

        [Column("Kategori")]
        [Display(Name = "Kategori")]
        public int KategoriId { get; set; } = LookupIds.CarCategory.Ekonomik;

        // Kategori bilgisini lookup tablosundan okumaya yarayan navigasyon özelliği.
        public CarCategoryLookup? KategoriBilgisi { get; set; }

        [Display(Name = "Fotoğraf Verisi")]
        public byte[]? FotoVerisi { get; set; }

        [Display(Name = "Fotoğraf İçerik Türü")]
        [StringLength(100, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string? FotoIcerikTuru { get; set; }

        [NotMapped]
        // Görsel var mı kontrolünü görünüm tarafında basitleştirmek için hesaplanan alan.
        public bool HasPhoto => (FotoVerisi?.Length ?? 0) > 0;

        // Bir aracın zaman içindeki tüm rezervasyon kayıtları burada tutulur.
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
