using System.ComponentModel.DataAnnotations;
using RentACar.Infrastructure;

namespace RentACar.ViewModels
{
    // Giriş formunda ihtiyaç duyulan alanları ayrı bir modelde toplar.
    public class LoginViewModel
    {
        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [EmailAddress(ErrorMessage = AppMessages.Validation.EmailInvalid)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
