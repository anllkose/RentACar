using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RentACar.Infrastructure;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers
{
    // Kullanıcı giriş, kayıt ve çıkış işlemlerini yöneten denetleyici.
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            // Boş giriş modelini göndererek formu başlatır.
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Form doğrulaması başarısızsa kullanıcıya aynı ekranı geri döndürür.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // E-posta ve parola ile oturum açma denemesi yapar.
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            // Kimlik doğrulama başarısızsa genel hata mesajı ekler.
            ModelState.AddModelError(string.Empty, AppMessages.Account.InvalidLogin);
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            // Boş kayıt modelini gönderir.
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Model doğrulaması başarısızsa kayıt ekranında kalır.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Form verilerinden yeni kullanıcı nesnesini oluşturur.
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                AdSoyad = model.AdSoyad,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                // Identity'den dönen tüm hataları ModelState'e taşır.
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Kullanici");
            await _signInManager.SignInAsync(user, false);

            // Başarılı kayıt sonrasında kullanıcıyı ana sayfaya yönlendirir.
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Mevcut kullanıcı oturumunu kapatır.
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            // Yetkisiz erişim durumunda gösterilen sayfayı döndürür.
            return View();
        }
    }
}
