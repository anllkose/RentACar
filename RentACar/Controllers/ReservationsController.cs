using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Infrastructure;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers
{
    [Authorize]
    // Rezervasyon oluşturma, düzenleme, onay ve mesajlaşma akışını yönetir.
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? durumId = null, string? kullaniciAdi = null)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var statusFilters = await _context.ReservationStatusLookups
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync();

            var query = _context.Reservations
                .Include(x => x.Car)
                .Include(x => x.User)
                .Include(x => x.DurumBilgisi)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(x => x.UserId == userId);
            }
            else if (!string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                var normalizedSearch = kullaniciAdi.Trim();
                query = query.Where(x =>
                    x.User != null &&
                    (
                        (x.User.AdSoyad != null && x.User.AdSoyad.Contains(normalizedSearch)) ||
                        (x.User.Email != null && x.User.Email.Contains(normalizedSearch))
                    ));
            }

            if (durumId.HasValue)
            {
                query = query.Where(x => x.DurumId == durumId.Value);
            }

            ViewBag.SelectedStatusId = durumId;
            ViewBag.StatusFilters = statusFilters;
            ViewBag.KullaniciAdi = kullaniciAdi?.Trim();

            var reservations = await query
                .OrderByDescending(x => x.BaslangicTarihi)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _context.Reservations
                .Include(x => x.Car)
                    .ThenInclude(x => x!.KategoriBilgisi)
                .Include(x => x.User)
                .Include(x => x.DurumBilgisi)
                .Include(x => x.Messages.OrderBy(m => m.OlusturulmaTarihi))
                    .ThenInclude(x => x.Sender)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation is null || !CanAccessReservation(reservation))
            {
                return NotFound();
            }

            return View(BuildDetailsViewModel(reservation));
        }

        public async Task<IActionResult> Create(int? carId)
        {
            var model = new ReservationFormViewModel();
            await PopulateCarsAsync(model, null);

            if (carId.HasValue)
            {
                model.CarId = carId.Value;
                await EnsureSelectedCarOptionAsync(model);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationFormViewModel model)
        {
            await PopulateCarsAsync(model, null);
            await EnsureSelectedCarOptionAsync(model);

            if (!await ValidateReservationAsync(model))
            {
                return View(model);
            }

            var reservation = new Reservation
            {
                UserId = GetCurrentUserId() ?? string.Empty,
                CarId = model.CarId,
                BaslangicTarihi = model.BaslangicTarihi.Date,
                BitisTarihi = model.BitisTarihi.Date,
                Notlar = model.Notlar,
                DurumId = LookupIds.ReservationStatus.Beklemede,
                IsDeleted = false
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = AppMessages.Reservations.Created;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation is null || !CanAccessReservation(reservation) || !CanEditReservation(reservation))
            {
                return NotFound();
            }

            var model = new ReservationFormViewModel
            {
                Id = reservation.Id,
                CarId = reservation.CarId,
                BaslangicTarihi = reservation.BaslangicTarihi.Date,
                BitisTarihi = reservation.BitisTarihi.Date,
                Notlar = reservation.Notlar
            };

            await PopulateCarsAsync(model, reservation.Id);
            await EnsureSelectedCarOptionAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReservationFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation is null || !CanAccessReservation(reservation) || !CanEditReservation(reservation))
            {
                return NotFound();
            }

            await PopulateCarsAsync(model, id);
            await EnsureSelectedCarOptionAsync(model);
            if (!await ValidateReservationAsync(model, id))
            {
                return View(model);
            }

            reservation.CarId = model.CarId;
            reservation.BaslangicTarihi = model.BaslangicTarihi.Date;
            reservation.BitisTarihi = model.BitisTarihi.Date;
            reservation.Notlar = model.Notlar;
            reservation.DurumId = LookupIds.ReservationStatus.Beklemede;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = AppMessages.Reservations.Updated;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            return NotFound();
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            return NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, int statusId, string? reddedilmeNedeni = null, string? returnUrl = null)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation is null || !CanAccessReservation(reservation))
            {
                return NotFound();
            }

            if (statusId == LookupIds.ReservationStatus.Reddedildi)
            {
                reddedilmeNedeni = (reddedilmeNedeni ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(reddedilmeNedeni))
                {
                    TempData["ErrorMessage"] = AppMessages.Reservations.RejectReasonRequired;
                    return RedirectToLocalOrIndex(returnUrl);
                }

                if (reddedilmeNedeni.Length > 300)
                {
                    TempData["ErrorMessage"] = AppMessages.Reservations.RejectReasonMaxLength;
                    return RedirectToLocalOrIndex(returnUrl);
                }

                reservation.ReddedilmeNedeni = reddedilmeNedeni;
            }
            else
            {
                reservation.ReddedilmeNedeni = null;
            }

            reservation.DurumId = statusId;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = AppMessages.Reservations.StatusUpdated;
            return RedirectToLocalOrIndex(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string? returnUrl = null)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation is null || !CanAccessReservation(reservation) || !CanCancelReservation(reservation))
            {
                TempData["ErrorMessage"] = AppMessages.Reservations.CancelNotAllowed;
                return RedirectToLocalOrIndex(returnUrl);
            }

            reservation.DurumId = LookupIds.ReservationStatus.IptalEdildi;
            reservation.ReddedilmeNedeni = null;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = AppMessages.Reservations.Cancelled;
            return RedirectToLocalOrIndex(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMessage(int reservationId, string yeniMesaj)
        {
            var reservation = await _context.Reservations
                .Include(x => x.Car)
                .Include(x => x.User)
                .Include(x => x.DurumBilgisi)
                .Include(x => x.Messages.OrderBy(m => m.OlusturulmaTarihi))
                    .ThenInclude(x => x.Sender)
                .FirstOrDefaultAsync(x => x.Id == reservationId);

            if (reservation is null || !CanAccessReservation(reservation))
            {
                return NotFound();
            }

            if (reservation.DurumId != LookupIds.ReservationStatus.Onaylandi)
            {
                TempData["ErrorMessage"] = AppMessages.Reservations.MessagingOnlyApproved;
                return RedirectToAction(nameof(Details), new { id = reservationId });
            }

            yeniMesaj = (yeniMesaj ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(yeniMesaj))
            {
                ModelState.AddModelError(nameof(ReservationDetailsViewModel.YeniMesaj), AppMessages.Reservations.MessageRequired);
                return View(nameof(Details), BuildDetailsViewModel(reservation, yeniMesaj));
            }

            if (yeniMesaj.Length > 600)
            {
                ModelState.AddModelError(nameof(ReservationDetailsViewModel.YeniMesaj), AppMessages.Reservations.MessageMaxLength);
                return View(nameof(Details), BuildDetailsViewModel(reservation, yeniMesaj));
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var message = new ReservationMessage
            {
                ReservationId = reservation.Id,
                SenderId = userId,
                Icerik = yeniMesaj,
                OlusturulmaTarihi = DateTime.Now,
                AdminTarafindanGonderildi = User.IsInRole("Admin")
            };

            _context.ReservationMessages.Add(message);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = AppMessages.Reservations.MessageSent;
            return RedirectToAction(nameof(Details), new { id = reservationId });
        }

        [HttpGet]
        public async Task<IActionResult> AvailableCars(DateTime baslangicTarihi, DateTime bitisTarihi, int? reservationId = null)
        {
            if (bitisTarihi.Date < baslangicTarihi.Date)
            {
                return Json(Array.Empty<object>());
            }

            var cars = await BuildAvailableCarsQuery(baslangicTarihi.Date, bitisTarihi.Date, reservationId)
                .OrderBy(x => x.Marka)
                .ThenBy(x => x.Model)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Marka} {x.Model} - {x.GunlukFiyat:C0} / gün"
                })
                .ToListAsync();

            return Json(cars);
        }

        private bool CanAccessReservation(Reservation reservation)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var userId = GetCurrentUserId();
            return !string.IsNullOrWhiteSpace(userId) && reservation.UserId == userId;
        }

        private bool CanEditReservation(Reservation reservation)
        {
            return !User.IsInRole("Admin") &&
                   !reservation.IsDeleted &&
                   reservation.DurumId == LookupIds.ReservationStatus.Beklemede;
        }

        private bool CanCancelReservation(Reservation reservation)
        {
            return !User.IsInRole("Admin") &&
                   !reservation.IsDeleted &&
                   reservation.DurumId == LookupIds.ReservationStatus.Beklemede;
        }

        private ReservationDetailsViewModel BuildDetailsViewModel(Reservation reservation, string? yeniMesaj = null)
        {
            return new ReservationDetailsViewModel
            {
                Reservation = reservation,
                Messages = reservation.Messages.OrderBy(x => x.OlusturulmaTarihi).ToList(),
                ReservationId = reservation.Id,
                YeniMesaj = yeniMesaj ?? string.Empty,
                KullaniciAdminMi = User.IsInRole("Admin")
            };
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private IActionResult RedirectToLocalOrIndex(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCarsAsync(ReservationFormViewModel model, int? reservationId)
        {
            model.Cars = await BuildAvailableCarsQuery(model.BaslangicTarihi.Date, model.BitisTarihi.Date, reservationId)
                .OrderBy(x => x.Marka)
                .ThenBy(x => x.Model)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Marka} {x.Model} - {x.GunlukFiyat:C0} / gün"
                })
                .ToListAsync();
        }

        private async Task EnsureSelectedCarOptionAsync(ReservationFormViewModel model)
        {
            if (model.CarId <= 0 || model.Cars.Any(x => x.Value == model.CarId.ToString()))
            {
                return;
            }

            var selectedCar = await _context.Cars
                .Where(x => x.Id == model.CarId)
                .Select(x => new
                {
                    x.Id,
                    x.Marka,
                    x.Model,
                    x.GunlukFiyat
                })
                .FirstOrDefaultAsync();

            if (selectedCar is null)
            {
                return;
            }

            model.Cars.Insert(0, new SelectListItem
            {
                Value = selectedCar.Id.ToString(),
                Text = $"{selectedCar.Marka} {selectedCar.Model} - {selectedCar.GunlukFiyat:C0} / gün",
                Selected = true
            });
        }

        private IQueryable<Car> BuildAvailableCarsQuery(DateTime baslangicTarihi, DateTime bitisTarihi, int? reservationId)
        {
            var query = _context.Cars.Where(x => x.MusaitMi);

            if (bitisTarihi < baslangicTarihi)
            {
                return query.Where(_ => false);
            }

            return query.Where(car => !_context.Reservations.Any(reservation =>
                reservation.CarId == car.Id &&
                reservation.Id != reservationId &&
                reservation.DurumId != LookupIds.ReservationStatus.IptalEdildi &&
                reservation.DurumId != LookupIds.ReservationStatus.Reddedildi &&
                baslangicTarihi <= reservation.BitisTarihi &&
                bitisTarihi >= reservation.BaslangicTarihi));
        }

        private async Task<bool> ValidateReservationAsync(ReservationFormViewModel model, int? reservationId = null)
        {
            if (!ModelState.IsValid)
            {
                return false;
            }

            if (model.BitisTarihi < model.BaslangicTarihi)
            {
                ModelState.AddModelError(string.Empty, AppMessages.Reservations.EndBeforeStart);
                return false;
            }

            if (model.BaslangicTarihi.Date < DateTime.Today)
            {
                ModelState.AddModelError(string.Empty, AppMessages.Reservations.PastDateNotAllowed);
                return false;
            }

            var overlapExists = await _context.Reservations.AnyAsync(x =>
                x.CarId == model.CarId &&
                x.Id != reservationId &&
                x.DurumId != LookupIds.ReservationStatus.IptalEdildi &&
                x.DurumId != LookupIds.ReservationStatus.Reddedildi &&
                model.BaslangicTarihi <= x.BitisTarihi &&
                model.BitisTarihi >= x.BaslangicTarihi);

            if (overlapExists)
            {
                ModelState.AddModelError(string.Empty, AppMessages.Reservations.OverlappingReservation);
                return false;
            }

            var currentUserId = GetCurrentUserId();
            if (!string.IsNullOrWhiteSpace(currentUserId))
            {
                var userOverlapExists = await _context.Reservations.AnyAsync(x =>
                    x.UserId == currentUserId &&
                    x.Id != reservationId &&
                    x.DurumId != LookupIds.ReservationStatus.IptalEdildi &&
                    x.DurumId != LookupIds.ReservationStatus.Reddedildi &&
                    model.BaslangicTarihi <= x.BitisTarihi &&
                    model.BitisTarihi >= x.BaslangicTarihi);

                if (userOverlapExists)
                {
                    ModelState.AddModelError(string.Empty, AppMessages.Reservations.UserAlreadyHasReservationInDateRange);
                    return false;
                }
            }

            return true;
        }
    }
}
