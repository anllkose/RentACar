using Microsoft.AspNetCore.Identity;

namespace RentACar.Infrastructure
{
    // Uygulamadaki kullanıcıya görünen sabit metinleri tek merkezde tutar.
    public static class AppMessages
    {
        // DataAnnotations kaynaklı alan doğrulama mesajları.
        public static class Validation
        {
            public const string Required = "{0} zorunludur.";
            public const string EmailInvalid = "Geçerli bir e-posta adresi giriniz.";
            public const string MinLength = "{0} en az {1} karakter olmalıdır.";
            public const string MaxLength = "{0} en fazla {1} karakter olabilir.";
            public const string Range = "{0} {1} ile {2} arasında olmalıdır.";
            public const string Compare = "Girilen değerler birbiriyle uyuşmuyor.";
        }

        // ASP.NET model binding sürecinde oluşan framework mesajları.
        public static class ModelBinding
        {
            public const string ValueMustBeNumber = "{0} alanına geçerli bir sayı giriniz.";
            public const string AttemptedValueInvalid = "{0} alanı için girilen değer geçersiz.";
            public const string MissingBindRequiredValue = "{0} alanı zorunludur.";
            public const string MissingKeyOrValue = "Bu alan zorunludur.";
            public const string MissingRequestBody = "İstek verisi bulunamadı.";
            public const string NonPropertyUnknownValue = "Geçersiz bir değer girildi.";
            public const string NonPropertyAttemptedValueInvalid = "Girilen değer geçersiz.";
            public const string NonPropertyValueMustBeNumber = "Geçerli bir sayı giriniz.";
        }

        // Hesap giriş ve kayıt sürecinde kullanılan mesajlar.
        public static class Account
        {
            public const string InvalidLogin = "E-posta veya şifre hatalı.";
        }

        // Yönetim ekranındaki rol ve kullanıcı işlemlerine ait mesajlar.
        public static class Admin
        {
            public const string UserNotFound = "Kullanıcı bulunamadı.";
            public const string CannotRemoveOwnManagerRole = "Kendi yönetici rolünü kaldıramazsın.";
            public const string AtLeastOneManagerRequired = "Sistemde en az bir yönetici kalmalı.";
            public const string AtLeastOneAdminRequired = "Sistemde en az bir admin kalmalı.";
            public const string UserRoleUpdated = "Kullanıcı rolü güncellendi.";
        }

        // Araç yönetimi ve fotoğraf yükleme akışındaki mesajlar.
        public static class Cars
        {
            public const string Created = "Araç eklendi.";
            public const string Updated = "Araç güncellendi.";
            public const string Deleted = "Araç silindi.";
            public const string ActiveReservationDeleteBlocked = "Aktif rezervasyonu olan araç silinemez.";
            public const string DuplicatePlateOnCreate = "Bu plaka ile kayıtlı başka bir araç zaten var.";
            public const string DuplicatePlateOnEdit = "Bu plaka başka bir araçta kullanılıyor.";
            public const string PhotoInvalidExtension = "Sadece JPG, PNG veya WEBP formatında fotoğraf yükleyebilirsin.";
            public const string PhotoInvalidContentType = "Geçersiz dosya türü tespit edildi.";
            public const string PhotoTooLarge = "Fotoğraf boyutu en fazla 5 MB olabilir.";
        }

        // Rezervasyon ve rezervasyon mesajlaşması tarafındaki kurallar.
        public static class Reservations
        {
            public const string Created = "Rezervasyon oluşturuldu.";
            public const string Updated = "Rezervasyon güncellendi.";
            public const string Cancelled = "Rezervasyon iptal edildi.";
            public const string RejectReasonRequired = "Red nedeni boş bırakılamaz.";
            public const string RejectReasonMaxLength = "Red nedeni en fazla 300 karakter olabilir.";
            public const string StatusUpdated = "Rezervasyon durumu güncellendi.";
            public const string MessagingOnlyApproved = "Mesajlaşma yalnızca onaylanan rezervasyonlarda kullanılabilir.";
            public const string MessageRequired = "Mesaj alanı boş bırakılamaz.";
            public const string MessageMaxLength = "Mesaj en fazla 600 karakter olabilir.";
            public const string MessageSent = "Mesaj gönderildi.";
            public const string EndBeforeStart = "Bitiş tarihi başlangıç tarihinden önce olamaz.";
            public const string PastDateNotAllowed = "Geçmiş bir tarih için rezervasyon oluşturulamaz.";
            public const string OverlappingReservation = "Bu araç seçilen tarih aralığında zaten rezerve edilmiş.";
            public const string UserAlreadyHasReservationInDateRange = "Aynı tarih aralığında yalnızca bir rezervasyon oluşturabilirsin.";
            public const string CancelNotAllowed = "Bu rezervasyon artık iptal edilemez.";
        }
    }

    // Identity'nin varsayılan İngilizce hata üreticisini Türkçe karşılıklarla değiştirir.
    public sealed class TurkishIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() => Create(nameof(DefaultError), "Bilinmeyen bir işlem hatası oluştu.");
        public override IdentityError ConcurrencyFailure() => Create(nameof(ConcurrencyFailure), "Kayıt başka bir işlem tarafından değiştirildi. Lütfen tekrar deneyiniz.");
        public override IdentityError PasswordMismatch() => Create(nameof(PasswordMismatch), "Mevcut şifre hatalı.");
        public override IdentityError InvalidToken() => Create(nameof(InvalidToken), "Geçersiz işlem anahtarı.");
        public override IdentityError LoginAlreadyAssociated() => Create(nameof(LoginAlreadyAssociated), "Bu giriş başka bir kullanıcıyla ilişkilendirilmiş.");
        public override IdentityError InvalidUserName(string? userName) => Create(nameof(InvalidUserName), "Kullanıcı adı geçersiz.");
        public override IdentityError InvalidEmail(string? email) => Create(nameof(InvalidEmail), AppMessages.Validation.EmailInvalid);
        public override IdentityError DuplicateUserName(string? userName) => Create(nameof(DuplicateUserName), "Bu e-posta adresi zaten kullanılıyor.");
        public override IdentityError DuplicateEmail(string? email) => Create(nameof(DuplicateEmail), "Bu e-posta adresi zaten kullanılıyor.");
        public override IdentityError InvalidRoleName(string? role) => Create(nameof(InvalidRoleName), "Rol adı geçersiz.");
        public override IdentityError DuplicateRoleName(string? role) => Create(nameof(DuplicateRoleName), "Bu rol zaten tanımlı.");
        public override IdentityError UserAlreadyHasPassword() => Create(nameof(UserAlreadyHasPassword), "Kullanıcı için zaten bir şifre tanımlı.");
        public override IdentityError UserLockoutNotEnabled() => Create(nameof(UserLockoutNotEnabled), "Bu kullanıcı için kilitleme özelliği aktif değil.");
        public override IdentityError UserAlreadyInRole(string? role) => Create(nameof(UserAlreadyInRole), "Kullanıcı zaten bu rolde.");
        public override IdentityError UserNotInRole(string? role) => Create(nameof(UserNotInRole), "Kullanıcı bu rolde bulunmuyor.");
        public override IdentityError PasswordTooShort(int length) => Create(nameof(PasswordTooShort), $"Şifre en az {length} karakter olmalıdır.");
        public override IdentityError PasswordRequiresNonAlphanumeric() => Create(nameof(PasswordRequiresNonAlphanumeric), "Şifre en az bir özel karakter içermelidir.");
        public override IdentityError PasswordRequiresDigit() => Create(nameof(PasswordRequiresDigit), "Şifre en az bir rakam içermelidir.");
        public override IdentityError PasswordRequiresLower() => Create(nameof(PasswordRequiresLower), "Şifre en az bir küçük harf içermelidir.");
        public override IdentityError PasswordRequiresUpper() => Create(nameof(PasswordRequiresUpper), "Şifre en az bir büyük harf içermelidir.");
        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Create(nameof(PasswordRequiresUniqueChars), $"Şifre en az {uniqueChars} farklı karakter içermelidir.");

        // Tüm override'larda aynı nesne üretim biçimini tekrar etmemek için yardımcı metod.
        private static IdentityError Create(string code, string description) => new()
        {
            Code = code,
            Description = description
        };
    }
}
