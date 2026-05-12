using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentACar.Infrastructure;

namespace RentACar.ViewModels
{
    // Rezervasyon oluşturma ve güncelleme formları aynı view model'i paylaşır.
    public class ReservationFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [Display(Name = "Araç")]
        public int CarId { get; set; }

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Başlangıç Tarihi")]
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

        [Required(ErrorMessage = AppMessages.Validation.Required)]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime BitisTarihi { get; set; } = DateTime.Today.AddDays(1);

        [Display(Name = "Not")]
        public string? Notlar { get; set; }

        // Dropdown içeriği controller tarafından tarih aralığına göre doldurulur.
        public List<SelectListItem> Cars { get; set; } = new();
    }
}
