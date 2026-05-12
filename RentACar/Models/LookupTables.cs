namespace RentACar.Models
{
    // Lookup tablolarının sabit ID değerlerini tek merkezde toplar.
    public static class LookupIds
    {
        public static class CarCategory
        {
            public const int Ekonomik = 1;
            public const int Orta = 2;
            public const int Luks = 3;
            public const int Suv = 4;
        }

        public static class ReservationStatus
        {
            public const int Beklemede = 1;
            public const int Onaylandi = 2;
            public const int IptalEdildi = 3;
            public const int Reddedildi = 4;
        }
    }

    // Araç kategorileri için veritabanında tutulan lookup kaydı.
    public class CarCategoryLookup
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }

    // Rezervasyon durumları için veritabanında tutulan lookup kaydı.
    public class ReservationStatusLookup
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
