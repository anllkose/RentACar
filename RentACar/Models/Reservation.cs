using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RentACar.Infrastructure;

namespace RentACar.Models
{
    // Araç rezervasyon kaydını temsil eden varlık modeli.
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int CarId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BaslangicTarihi { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BitisTarihi { get; set; }

        [StringLength(250, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string? Notlar { get; set; }

        // Veritabanındaki mevcut Durum kolonunu korur ama uygulama tarafında gerçek FK olarak kullanılır.
        [Column("Durum")]
        public int DurumId { get; set; } = LookupIds.ReservationStatus.Beklemede;

        public ReservationStatusLookup? DurumBilgisi { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        [Column("ReddedilmeNedeni")]
        [StringLength(300, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string? ReddedilmeNedeni { get; set; }

        public Car? Car { get; set; }
        public ApplicationUser? User { get; set; }
        public ICollection<ReservationMessage> Messages { get; set; } = new List<ReservationMessage>();
    }
}
