using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Infrastructure;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers
{
    [Authorize(Roles = "Admin,Yonetici")]
    // Yönetim paneli ve kullanıcı rol işlemlerini yöneten denetleyici.
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var roleSummary = await BuildUserRoleSummaryAsync();
            var users = await _context.Users
                .OrderByDescending(x => x.Id)
                .Take(5)
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                ToplamArac = await _context.Cars.CountAsync(),
                MusaitArac = await _context.Cars.CountAsync(x => x.MusaitMi),
                PasifArac = await _context.Cars.CountAsync(x => !x.MusaitMi),
                ToplamRezervasyon = await _context.Reservations.CountAsync(),
                BekleyenRezervasyon = await _context.Reservations.CountAsync(x => x.DurumId == LookupIds.ReservationStatus.Beklemede),
                OnaylananRezervasyon = await _context.Reservations.CountAsync(x => x.DurumId == LookupIds.ReservationStatus.Onaylandi),
                ToplamKullanici = await _context.Users.CountAsync(),
                AdminSayisi = roleSummary.AdminSayisi,
                YoneticiSayisi = roleSummary.YoneticiSayisi,
                OrtalamaGunlukFiyat = await _context.Cars.AnyAsync()
                    ? (await _context.Cars.ToListAsync()).Average(x => x.GunlukFiyat)
                    : 0,
                BekleyenRezervasyonlar = await _context.Reservations
                    .Include(x => x.Car)
                    .Include(x => x.User)
                    .Include(x => x.DurumBilgisi)
                    .Where(x => x.DurumId == LookupIds.ReservationStatus.Beklemede)
                    .OrderBy(x => x.BaslangicTarihi)
                    .Take(6)
                    .ToListAsync(),
                SonRezervasyonlar = await _context.Reservations
                    .Include(x => x.Car)
                    .Include(x => x.User)
                    .Include(x => x.DurumBilgisi)
                    .OrderByDescending(x => x.Id)
                    .Take(6)
                    .ToListAsync(),
                SonKullanicilar = users,
                DusukMusaitliktekiAraclar = await _context.Cars
                    .Include(x => x.Reservations)
                    .Where(x => x.MusaitMi)
                    .OrderByDescending(x => x.Reservations.Count(r =>
                        r.DurumId == LookupIds.ReservationStatus.Beklemede ||
                        r.DurumId == LookupIds.ReservationStatus.Onaylandi))
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        [Authorize(Roles = "Yonetici")]
        public async Task<IActionResult> Users()
        {
            var roleSummary = await BuildUserRoleSummaryAsync();
            var model = new AdminDashboardViewModel
            {
                ToplamKullanici = roleSummary.Kullanicilar.Count,
                AdminSayisi = roleSummary.AdminSayisi,
                YoneticiSayisi = roleSummary.YoneticiSayisi,
                Kullanicilar = roleSummary.Kullanicilar
            };

            return View(model);
        }

        [Authorize(Roles = "Yonetici")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(string userId, string roleName, bool grantRole)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user is null)
            {
                TempData["ErrorMessage"] = AppMessages.Admin.UserNotFound;
                return RedirectToAction(nameof(Users));
            }

            if (roleName == "Yonetici" && user.Email == User.Identity?.Name && !grantRole)
            {
                TempData["ErrorMessage"] = AppMessages.Admin.CannotRemoveOwnManagerRole;
                return RedirectToAction(nameof(Users));
            }

            if (!grantRole && roleName == "Yonetici")
            {
                var yoneticiler = await _userManager.GetUsersInRoleAsync("Yonetici");
                if (yoneticiler.Count <= 1 && await _userManager.IsInRoleAsync(user, "Yonetici"))
                {
                    TempData["ErrorMessage"] = AppMessages.Admin.AtLeastOneManagerRequired;
                    return RedirectToAction(nameof(Users));
                }
            }

            if (!grantRole && roleName == "Admin")
            {
                var adminler = await _userManager.GetUsersInRoleAsync("Admin");
                if (adminler.Count <= 1 && await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    TempData["ErrorMessage"] = AppMessages.Admin.AtLeastOneAdminRequired;
                    return RedirectToAction(nameof(Users));
                }
            }

            var isInRole = await _userManager.IsInRoleAsync(user, roleName);
            if (grantRole && !isInRole)
            {
                await _userManager.AddToRoleAsync(user, roleName);
            }
            else if (!grantRole && isInRole)
            {
                await _userManager.RemoveFromRoleAsync(user, roleName);
            }

            if (!await _userManager.IsInRoleAsync(user, "Kullanici"))
            {
                await _userManager.AddToRoleAsync(user, "Kullanici");
            }

            TempData["SuccessMessage"] = AppMessages.Admin.UserRoleUpdated;
            return RedirectToAction(nameof(Users));
        }

        private async Task<(List<AdminUserListItemViewModel> Kullanicilar, int AdminSayisi, int YoneticiSayisi)> BuildUserRoleSummaryAsync()
        {
            var users = await _context.Users
                .OrderBy(x => x.AdSoyad)
                .ToListAsync();

            var userItems = new List<AdminUserListItemViewModel>();
            var adminSayisi = 0;
            var yoneticiSayisi = 0;

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var isAdmin = roles.Contains("Admin");
                var isYonetici = roles.Contains("Yonetici");

                if (isAdmin)
                {
                    adminSayisi++;
                }

                if (isYonetici)
                {
                    yoneticiSayisi++;
                }

                userItems.Add(new AdminUserListItemViewModel
                {
                    Id = user.Id,
                    AdSoyad = user.AdSoyad,
                    Email = user.Email ?? string.Empty,
                    IsAdmin = isAdmin,
                    IsYonetici = isYonetici,
                    IsKullanici = roles.Contains("Kullanici")
                });
            }

            return (userItems, adminSayisi, yoneticiSayisi);
        }
    }
}
