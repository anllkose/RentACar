using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using RentACar.Infrastructure;

namespace RentACar.Models
{
    // Identity kullanıcı modelini uygulamaya özel alanlarla genişletir.
    public class ApplicationUser : IdentityUser
    {
        // Kullanıcının ad ve soyad bilgisini tutar.
        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [StringLength(100, ErrorMessage = AppMessages.Validation.MaxLength)]
        public string AdSoyad { get; set; } = string.Empty;
    }
}
