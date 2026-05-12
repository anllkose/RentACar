using System.ComponentModel.DataAnnotations;

namespace RentACar.Models
{
    // Rezervasyon üzerinden admin ve kullanıcı arasında gönderilen mesajı temsil eder.
    public class ReservationMessage
    {
        // Mesaj kimliği.
        public int Id { get; set; }

        // İlgili rezervasyon kimliği.
        public int ReservationId { get; set; }

        // Mesajı gönderen kullanıcı kimliği.
        [Required]
        public string SenderId { get; set; } = string.Empty;

        // Mesaj içeriği.
        [Required]
        [StringLength(600)]
        public string Icerik { get; set; } = string.Empty;

        // Mesajın oluşturulma zamanı.
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        // Mesajı gönderen kişinin admin olup olmadığını hızlı göstermek için tutulur.
        public bool AdminTarafindanGonderildi { get; set; }

        // İlişkili rezervasyon.
        public Reservation? Reservation { get; set; }

        // İlişkili gönderen kullanıcı.
        public ApplicationUser? Sender { get; set; }
    }
}
