using System.ComponentModel.DataAnnotations;
using RentACar.Infrastructure;
using RentACar.Models;

namespace RentACar.ViewModels
{
    // Detay ekranında rezervasyon bilgisi ve mesajlaşma alanını birlikte taşır.
    public class ReservationDetailsViewModel
    {
        public Reservation Reservation { get; set; } = new();
        public List<ReservationMessage> Messages { get; set; } = new();
        public int ReservationId { get; set; }

        [Required(ErrorMessage = AppMessages.Reservations.MessageRequired)]
        [StringLength(600, ErrorMessage = AppMessages.Reservations.MessageMaxLength)]
        [Display(Name = "Mesajınız")]
        public string YeniMesaj { get; set; } = string.Empty;

        // Görünüm tarafı rol bazlı mesaj balonu hizalamasını bununla ayırır.
        public bool KullaniciAdminMi { get; set; }
    }
}
