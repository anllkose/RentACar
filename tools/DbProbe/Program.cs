using Microsoft.Data.Sqlite;

var dbPath = args.Length > 0
    ? args[0]
    : @"C:\Users\Piech\source\repos\RentACar\RentACar\RentACar.db";

SQLitePCL.Batteries_V2.Init();

using var connection = new SqliteConnection($"Data Source={dbPath}");
connection.Open();

if (args.Length > 2 && args[1].Equals("delete-email", StringComparison.OrdinalIgnoreCase))
{
    var email = args[2];

    var userIdCommand = connection.CreateCommand();
    userIdCommand.CommandText = "SELECT Id FROM AspNetUsers WHERE Email = $email LIMIT 1;";
    userIdCommand.Parameters.AddWithValue("$email", email);
    var userId = userIdCommand.ExecuteScalar();

    if (userId is null)
    {
        Console.WriteLine("Deleted=0");
        return;
    }

    var id = Convert.ToInt32(userId);
    foreach (var sql in new[]
    {
        "DELETE FROM AspNetUserRoles WHERE UserId = $id;",
        "DELETE FROM AspNetUserClaims WHERE UserId = $id;",
        "DELETE FROM AspNetUserLogins WHERE UserId = $id;",
        "DELETE FROM AspNetUserTokens WHERE UserId = $id;",
        "DELETE FROM AspNetUsers WHERE Id = $id;"
    })
    {
        var deleteCommand = connection.CreateCommand();
        deleteCommand.CommandText = sql;
        deleteCommand.Parameters.AddWithValue("$id", id);
        deleteCommand.ExecuteNonQuery();
    }

    Console.WriteLine("Deleted=1");
    return;
}

if (args.Length > 1 && args[1].Equals("seed-cars", StringComparison.OrdinalIgnoreCase))
{
    var cars = new (string Marka, string Model, string Plaka, decimal GunlukFiyat, bool MusaitMi, string Aciklama, int Kategori, string? FotoUrl)[]
    {
        ("Renault", "Clio", "34 ECO 101", 1450m, true, "Sehir ici kullanim icin ekonomik secim", 1, null),
        ("Hyundai", "i20", "34 ECO 102", 1500m, true, "Dusuk yakit tuketimiyle gunluk kullanim icin ideal", 1, null),
        ("Kia", "Rio", "34 ECO 103", 1525m, true, "Pratik surus ve kompakt govde avantaji sunar", 1, null),
        ("Toyota", "Yaris", "34 ECO 104", 1580m, true, "Sehir trafiginde rahat hareket eden kompakt hatchback", 1, null),
        ("Opel", "Corsa", "34 ECO 105", 1600m, true, "Kisa ve orta mesafede dengeli performans sunar", 1, null),

        ("Fiat", "Egea", "34 ORT 201", 1750m, true, "Genis bagaj hacmiyle aile kullanimina uygundur", 2, null),
        ("Honda", "Civic", "34 ORT 202", 1825m, true, "Konfor ve surus dengesini iyi kuran sedan", 2, null),
        ("Skoda", "Octavia", "34 ORT 203", 1880m, true, "Genis ic hacimli orta segment secenek", 2, null),
        ("Peugeot", "308", "34 ORT 204", 1900m, true, "Modern kokpit ve akici surus deneyimi sunar", 2, null),
        ("Toyota", "Corolla", "34 ORT 205", 1950m, true, "Uzun kullanimda guven veren dengeli sedan", 2, null),

        ("Volkswagen", "Passat", "34 LUX 301", 2600m, true, "Konfor odakli premium sedan", 3, null),
        ("BMW", "320i", "34 LUX 302", 2850m, true, "Sportif surus karakteri ve prestijli gorunum", 3, null),
        ("Mercedes", "C200", "34 LUX 303", 3050m, true, "Sessiz surus ve yuksek konfor seviyesi", 3, null),
        ("Audi", "A4", "34 LUX 304", 3150m, true, "Sik tasarim ve teknolojik ic mekan", 3, null),
        ("Volvo", "S90", "34 LUX 305", 3250m, true, "Guvenlik ve zarif tasarimi bir arada sunar", 3, null),

        ("Nissan", "Qashqai", "34 SUV 401", 2350m, true, "Yuksek surus pozisyonu ve dengeli kullanim", 4, null),
        ("Dacia", "Duster", "34 SUV 402", 2400m, true, "Ekonomik SUV arayanlar icin guclu alternatif", 4, null),
        ("Peugeot", "3008", "34 SUV 403", 2480m, true, "Genis yasam alani ve modern tasarim", 4, null),
        ("Volkswagen", "Tiguan", "34 SUV 404", 2550m, true, "Uzun yol ve aile kullanimina uygun SUV", 4, null),
        ("Hyundai", "Tucson", "34 SUV 405", 2625m, true, "Ferah ic hacim ve guncel tasarim", 4, null)
    };

    foreach (var car in cars)
    {
        var existsCommand = connection.CreateCommand();
        existsCommand.CommandText = "SELECT COUNT(*) FROM Cars WHERE Plaka = $plaka;";
        existsCommand.Parameters.AddWithValue("$plaka", car.Plaka);
        var exists = Convert.ToInt32(existsCommand.ExecuteScalar());
        if (exists > 0)
        {
            continue;
        }

        var insertCommand = connection.CreateCommand();
        insertCommand.CommandText = """
INSERT INTO Cars (Marka, Model, Plaka, GunlukFiyat, MusaitMi, Aciklama, Kategori, FotoUrl)
VALUES ($marka, $model, $plaka, $gunlukFiyat, $musaitMi, $aciklama, $kategori, $fotoUrl);
""";
        insertCommand.Parameters.AddWithValue("$marka", car.Marka);
        insertCommand.Parameters.AddWithValue("$model", car.Model);
        insertCommand.Parameters.AddWithValue("$plaka", car.Plaka);
        insertCommand.Parameters.AddWithValue("$gunlukFiyat", car.GunlukFiyat);
        insertCommand.Parameters.AddWithValue("$musaitMi", car.MusaitMi);
        insertCommand.Parameters.AddWithValue("$aciklama", car.Aciklama);
        insertCommand.Parameters.AddWithValue("$kategori", car.Kategori);
        insertCommand.Parameters.AddWithValue("$fotoUrl", (object?)car.FotoUrl ?? DBNull.Value);
        insertCommand.ExecuteNonQuery();
    }

    Console.WriteLine("SeedCars=Done");
    return;
}

var countCommand = connection.CreateCommand();
countCommand.CommandText = "SELECT COUNT(*) FROM AspNetUsers;";
var count = Convert.ToInt32(countCommand.ExecuteScalar());

var carCountCommand = connection.CreateCommand();
carCountCommand.CommandText = "SELECT COUNT(*) FROM Cars;";
var carCount = Convert.ToInt32(carCountCommand.ExecuteScalar());

var userCommand = connection.CreateCommand();
userCommand.CommandText = """
SELECT Id, AdSoyad, Email
FROM AspNetUsers
ORDER BY Id;
""";

using var reader = userCommand.ExecuteReader();

Console.WriteLine($"UserCount={count}");
while (reader.Read())
{
    Console.WriteLine($"{reader.GetInt32(0)}|{reader.GetString(1)}|{reader.GetString(2)}");
}

Console.WriteLine($"CarCount={carCount}");
