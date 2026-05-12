namespace RentACar.ViewModels
{
    // Kullanıcı yönetim ekranındaki satır verisini temsil eder.
    public class AdminUserListItemViewModel
    {
        // Kullanıcının benzersiz kimliği.
        public string Id { get; set; } = string.Empty;
        // Kullanıcının ad-soyad bilgisi.
        public string AdSoyad { get; set; } = string.Empty;
        // Kullanıcının e-posta bilgisi.
        public string Email { get; set; } = string.Empty;
        // Admin rolüne sahip mi bilgisini gösterir.
        public bool IsAdmin { get; set; }
        // Yönetici rolüne sahip mi bilgisini gösterir.
        public bool IsYonetici { get; set; }
        // Kullanıcı rolüne sahip mi bilgisini gösterir.
        public bool IsKullanici { get; set; }
    }
}
