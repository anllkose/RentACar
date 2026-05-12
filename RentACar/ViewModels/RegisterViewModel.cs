using System.ComponentModel.DataAnnotations;
using RentACar.Infrastructure;

namespace RentACar.ViewModels
{
    // Kayıt ekranında kullanıcıdan toplanan temel bilgiler.
    public class RegisterViewModel
    {
        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [EmailAddress(ErrorMessage = AppMessages.Validation.EmailInvalid)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [MinLength(6, ErrorMessage = AppMessages.Validation.MinLength)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [Compare(nameof(Password), ErrorMessage = AppMessages.Validation.Compare)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
