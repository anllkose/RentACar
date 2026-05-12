namespace RentACar.Models
{
    // Hata sayfasında gösterilecek temel istek bilgisini taşır.
    public class ErrorViewModel
    {
        // İzleme/loglama için kullanılan istek kimliği.
        public string? RequestId { get; set; }

        // RequestId doluysa ekranda gösterim yapılacağını bildirir.
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
