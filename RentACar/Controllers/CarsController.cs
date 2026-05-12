using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Infrastructure;
using RentACar.Models;

namespace RentACar.Controllers
{
    // Filo ekranı ve admin araç yönetimi işlemlerini tek yerde toplar.
    public class CarsController : Controller
    {
        private const long MaxPhotoSizeInBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedPhotoExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private static readonly string[] AllowedPhotoContentTypes = ["image/jpeg", "image/png", "image/webp"];

        private readonly ApplicationDbContext _context;

        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int? kategoriId = null)
        {
            var categories = await _context.CarCategoryLookups
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync();

            var query = _context.Cars
                .Include(x => x.KategoriBilgisi)
                .AsQueryable();

            if (kategoriId.HasValue)
            {
                query = query.Where(x => x.KategoriId == kategoriId.Value);
            }

            ViewBag.SelectedCategoryId = kategoriId;
            ViewBag.Categories = categories;

            var cars = await query
                .OrderBy(x => x.KategoriId)
                .ThenBy(x => x.GunlukFiyat)
                .ThenBy(x => x.Marka)
                .ThenBy(x => x.Model)
                .ToListAsync();

            return View(cars);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var car = await _context.Cars
                .Include(x => x.KategoriBilgisi)
                .Include(x => x.Reservations.OrderByDescending(r => r.BaslangicTarihi))
                    .ThenInclude(x => x.User)
                .Include(x => x.Reservations)
                    .ThenInclude(x => x.DurumBilgisi)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (car is null)
            {
                return NotFound();
            }

            return View(car);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Photo(int id)
        {
            var car = await _context.Cars
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.FotoVerisi,
                    x.FotoIcerikTuru
                })
                .FirstOrDefaultAsync();

            if (car is null || (car.FotoVerisi?.Length ?? 0) == 0)
            {
                return NotFound();
            }

            return File(car.FotoVerisi!, car.FotoIcerikTuru ?? "image/jpeg");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesAsync();
            return View(new Car { MusaitMi = true, KategoriId = LookupIds.CarCategory.Ekonomik });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Car car, IFormFile? fotograf)
        {
            NormalizeCar(car);
            ValidatePhotoUpload(fotograf);

            await PopulateCategoriesAsync();

            if (!ModelState.IsValid)
            {
                return View(car);
            }

            await ApplyPhotoAsync(car, fotograf);
            _context.Cars.Add(car);

            if (!await TrySaveCarChangesAsync(car, AppMessages.Cars.DuplicatePlateOnCreate))
            {
                return View(car);
            }

            TempData["SuccessMessage"] = AppMessages.Cars.Created;
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car is null)
            {
                return NotFound();
            }

            await PopulateCategoriesAsync();
            return View(car);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Car car, IFormFile? fotograf)
        {
            if (id != car.Id)
            {
                return NotFound();
            }

            NormalizeCar(car);
            ValidatePhotoUpload(fotograf);

            await PopulateCategoriesAsync();

            if (!ModelState.IsValid)
            {
                return View(car);
            }

            var existingCar = await _context.Cars.FirstOrDefaultAsync(x => x.Id == id);
            if (existingCar is null)
            {
                return NotFound();
            }

            existingCar.Marka = car.Marka;
            existingCar.Model = car.Model;
            existingCar.Plaka = car.Plaka;
            existingCar.GunlukFiyat = car.GunlukFiyat;
            existingCar.KategoriId = car.KategoriId;
            existingCar.Aciklama = car.Aciklama;
            existingCar.MusaitMi = car.MusaitMi;

            if (fotograf is not null && fotograf.Length > 0)
            {
                await ApplyPhotoAsync(existingCar, fotograf);
            }

            if (!await TrySaveCarChangesAsync(existingCar, AppMessages.Cars.DuplicatePlateOnEdit))
            {
                return View(car);
            }

            TempData["SuccessMessage"] = AppMessages.Cars.Updated;
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car is null)
            {
                return NotFound();
            }

            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _context.Cars
                .Include(x => x.Reservations)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (car is null)
            {
                return NotFound();
            }

            if (car.Reservations.Any(x => x.DurumId == LookupIds.ReservationStatus.Beklemede || x.DurumId == LookupIds.ReservationStatus.Onaylandi))
            {
                TempData["ErrorMessage"] = AppMessages.Cars.ActiveReservationDeleteBlocked;
                return RedirectToAction(nameof(Index));
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = AppMessages.Cars.Deleted;
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesAsync()
        {
            var categoryOptions = await _context.CarCategoryLookups
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Ad
                })
                .ToListAsync();

            ViewBag.CategoryOptions = categoryOptions;
        }

        private static void NormalizeCar(Car car)
        {
            car.Marka = (car.Marka ?? string.Empty).Trim();
            car.Model = (car.Model ?? string.Empty).Trim();
            car.Plaka = (car.Plaka ?? string.Empty).Trim().ToUpperInvariant();
            car.Aciklama = string.IsNullOrWhiteSpace(car.Aciklama) ? null : car.Aciklama.Trim();
        }

        private static async Task ApplyPhotoAsync(Car car, IFormFile? fotograf)
        {
            if (fotograf is null || fotograf.Length == 0)
            {
                return;
            }

            await using var stream = new MemoryStream();
            await fotograf.CopyToAsync(stream);

            car.FotoVerisi = stream.ToArray();
            car.FotoIcerikTuru = fotograf.ContentType;
        }

        private void ValidatePhotoUpload(IFormFile? fotograf)
        {
            if (fotograf is null || fotograf.Length == 0)
            {
                return;
            }

            var extension = Path.GetExtension(fotograf.FileName).ToLowerInvariant();
            if (!AllowedPhotoExtensions.Contains(extension))
            {
                ModelState.AddModelError(string.Empty, AppMessages.Cars.PhotoInvalidExtension);
            }

            if (!AllowedPhotoContentTypes.Contains(fotograf.ContentType))
            {
                ModelState.AddModelError(string.Empty, AppMessages.Cars.PhotoInvalidContentType);
            }

            if (fotograf.Length > MaxPhotoSizeInBytes)
            {
                ModelState.AddModelError(string.Empty, AppMessages.Cars.PhotoTooLarge);
            }
        }

        private async Task<bool> TrySaveCarChangesAsync(Car car, string duplicatePlateMessage)
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                var entry = _context.Entry(car);
                entry.State = entry.State == EntityState.Added
                    ? EntityState.Detached
                    : EntityState.Unchanged;
                ModelState.AddModelError(nameof(Car.Plaka), duplicatePlateMessage);
                return false;
            }
        }
    }
}
