using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentACar.Models;

namespace RentACar.Data
{
    // Uygulamanın Entity Framework veritabanı bağlamı.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars => Set<Car>();
        public DbSet<CarCategoryLookup> CarCategoryLookups => Set<CarCategoryLookup>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<ReservationStatusLookup> ReservationStatusLookups => Set<ReservationStatusLookup>();
        public DbSet<ReservationMessage> ReservationMessages => Set<ReservationMessage>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Car>()
                .Property(x => x.GunlukFiyat)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Car>()
                .Property(x => x.FotoIcerikTuru)
                .HasMaxLength(100);

            builder.Entity<Car>()
                .HasIndex(x => x.Plaka)
                .IsUnique();

            builder.Entity<CarCategoryLookup>()
                .Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Entity<ReservationStatusLookup>()
                .Property(x => x.Id)
                .ValueGeneratedNever();

            // Cars tablosundaki Kategori kolonu lookup tablosundaki kategori kaydına bağlanır.
            builder.Entity<Car>()
                .HasOne(x => x.KategoriBilgisi)
                .WithMany(x => x.Cars)
                .HasForeignKey(x => x.KategoriId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reservations tablosundaki Durum kolonu lookup tablosundaki durum kaydına bağlanır.
            builder.Entity<Reservation>()
                .HasOne(x => x.DurumBilgisi)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.DurumId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>()
                .HasOne(x => x.Car)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ReservationMessage>()
                .HasOne(x => x.Reservation)
                .WithMany(x => x.Messages)
                .HasForeignKey(x => x.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ReservationMessage>()
                .HasOne(x => x.Sender)
                .WithMany()
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>()
                .HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<ReservationMessage>()
                .HasQueryFilter(x => !x.Reservation!.IsDeleted);

            builder.Entity<CarCategoryLookup>()
                .HasData(
                    new CarCategoryLookup { Id = LookupIds.CarCategory.Ekonomik, Ad = "Ekonomik", Aciklama = "Sehir ici kullanim ve uygun butce icin pratik secenekler." },
                    new CarCategoryLookup { Id = LookupIds.CarCategory.Orta, Ad = "Orta", Aciklama = "Gunluk konfor ve dengeli performans arayanlara ideal modeller." },
                    new CarCategoryLookup { Id = LookupIds.CarCategory.Luks, Ad = "Luks", Aciklama = "Premium surus deneyimi ve yuksek konfor sunan ozel araclar." },
                    new CarCategoryLookup { Id = LookupIds.CarCategory.Suv, Ad = "SUV", Aciklama = "Genis ic hacim ve guclu durus arayanlar icin SUV secenekleri." });

            builder.Entity<ReservationStatusLookup>()
                .HasData(
                    new ReservationStatusLookup { Id = LookupIds.ReservationStatus.Beklemede, Ad = "Beklemede" },
                    new ReservationStatusLookup { Id = LookupIds.ReservationStatus.Onaylandi, Ad = "Onaylandi" },
                    new ReservationStatusLookup { Id = LookupIds.ReservationStatus.IptalEdildi, Ad = "Iptal Edildi" },
                    new ReservationStatusLookup { Id = LookupIds.ReservationStatus.Reddedildi, Ad = "Reddedildi" });
        }
    }
}
