using System.Data;
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Infrastructure;
using RentACar.Models;

var builder = WebApplication.CreateBuilder(args);

// Uygulamanın tüm veri erişimi SQL Server LocalDB üstünden çalışır.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Kimlik doğrulama kuralları proje ihtiyacına göre sade tutuldu.
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddErrorDescriber<TurkishIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Framework kaynaklı model doğrulama mesajlarını da Türkçe karşılıklarla değiştiriyoruz.
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(fieldName =>
        string.Format(AppMessages.ModelBinding.ValueMustBeNumber, fieldName));
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, fieldName) =>
        string.Format(AppMessages.ModelBinding.AttemptedValueInvalid, fieldName));
    options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(fieldName =>
        string.Format(AppMessages.ModelBinding.MissingBindRequiredValue, fieldName));
    options.ModelBindingMessageProvider.SetMissingKeyOrValueAccessor(() =>
        AppMessages.ModelBinding.MissingKeyOrValue);
    options.ModelBindingMessageProvider.SetMissingRequestBodyRequiredValueAccessor(() =>
        AppMessages.ModelBinding.MissingRequestBody);
    options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(value =>
        AppMessages.ModelBinding.NonPropertyAttemptedValueInvalid);
    options.ModelBindingMessageProvider.SetNonPropertyUnknownValueIsInvalidAccessor(() =>
        AppMessages.ModelBinding.NonPropertyUnknownValue);
    options.ModelBindingMessageProvider.SetNonPropertyValueMustBeANumberAccessor(() =>
        AppMessages.ModelBinding.NonPropertyValueMustBeNumber);
});

var app = builder.Build();

var supportedCultures = new[] { new CultureInfo("tr-TR") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("tr-TR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

if (!app.Environment.IsDevelopment())
{
    // Production ortamında güvenlik katmanlarını açıp hata detayını gizliyoruz.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRequestLocalization(localizationOptions);
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var environment = services.GetRequiredService<IWebHostEnvironment>();

    // İlk açılışta veritabanını hazırlar, eski fotoğrafları yeni DB yapısına taşır.
    await context.Database.EnsureCreatedAsync();
    await EnsureLookupTablesAsync(context);
    await EnsureCarPhotoStorageAsync(context);
    await EnsureReservationRejectionReasonFieldAsync(context);
    await MigrateLegacyCarPhotosAsync(context, environment);
    await DropLegacyCarPhotoUrlColumnAsync(context);

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    await DbSeeder.SeedAsync(context, userManager, roleManager);
}

app.Run();

static async Task EnsureLookupTablesAsync(ApplicationDbContext context)
{
    // Lookup tabloları mevcut veritabanında yoksa oluşturulur ve sabit kayıtlar eklenir.
    const string sql = """
        IF OBJECT_ID('CarCategoryLookups', 'U') IS NULL
        BEGIN
            CREATE TABLE CarCategoryLookups
            (
                Id int NOT NULL PRIMARY KEY,
                Ad nvarchar(50) NOT NULL,
                Aciklama nvarchar(200) NULL
            );
        END;

        IF OBJECT_ID('ReservationStatusLookups', 'U') IS NULL
        BEGIN
            CREATE TABLE ReservationStatusLookups
            (
                Id int NOT NULL PRIMARY KEY,
                Ad nvarchar(50) NOT NULL
            );
        END;

        IF NOT EXISTS (SELECT 1 FROM CarCategoryLookups WHERE Id = 1)
            INSERT INTO CarCategoryLookups (Id, Ad, Aciklama) VALUES (1, N'Ekonomik', N'Sehir ici kullanim ve uygun butce icin pratik secenekler.');
        IF NOT EXISTS (SELECT 1 FROM CarCategoryLookups WHERE Id = 2)
            INSERT INTO CarCategoryLookups (Id, Ad, Aciklama) VALUES (2, N'Orta', N'Gunluk konfor ve dengeli performans arayanlara ideal modeller.');
        IF NOT EXISTS (SELECT 1 FROM CarCategoryLookups WHERE Id = 3)
            INSERT INTO CarCategoryLookups (Id, Ad, Aciklama) VALUES (3, N'Luks', N'Premium surus deneyimi ve yuksek konfor sunan ozel araclar.');
        IF NOT EXISTS (SELECT 1 FROM CarCategoryLookups WHERE Id = 4)
            INSERT INTO CarCategoryLookups (Id, Ad, Aciklama) VALUES (4, N'SUV', N'Genis ic hacim ve guclu durus arayanlar icin SUV secenekleri.');

        IF NOT EXISTS (SELECT 1 FROM ReservationStatusLookups WHERE Id = 1)
            INSERT INTO ReservationStatusLookups (Id, Ad) VALUES (1, N'Beklemede');
        IF NOT EXISTS (SELECT 1 FROM ReservationStatusLookups WHERE Id = 2)
            INSERT INTO ReservationStatusLookups (Id, Ad) VALUES (2, N'Onaylandi');
        IF NOT EXISTS (SELECT 1 FROM ReservationStatusLookups WHERE Id = 3)
            INSERT INTO ReservationStatusLookups (Id, Ad) VALUES (3, N'Iptal Edildi');
        IF NOT EXISTS (SELECT 1 FROM ReservationStatusLookups WHERE Id = 4)
            INSERT INTO ReservationStatusLookups (Id, Ad) VALUES (4, N'Reddedildi');
        """;

    await context.Database.ExecuteSqlRawAsync(sql);
}

static async Task EnsureCarPhotoStorageAsync(ApplicationDbContext context)
{
    // Eski veritabanlarında eksik olabilir diye fotoğraf kolonlarını güvenle ekliyoruz.
    const string sql = """
        IF COL_LENGTH('Cars', 'FotoVerisi') IS NULL
            ALTER TABLE Cars ADD FotoVerisi varbinary(max) NULL;

        IF COL_LENGTH('Cars', 'FotoIcerikTuru') IS NULL
            ALTER TABLE Cars ADD FotoIcerikTuru nvarchar(100) NULL;
        """;

    await context.Database.ExecuteSqlRawAsync(sql);
}

static async Task EnsureReservationRejectionReasonFieldAsync(ApplicationDbContext context)
{
    // Red nedenini saklamak için eski kolonu yeni isme taşıyıp yoksa oluştururuz.
    const string sql = """
        IF COL_LENGTH('Reservations', 'ReddedilmeNedeni') IS NULL
        BEGIN
            IF COL_LENGTH('Reservations', 'SilinmeNedeni') IS NOT NULL
                EXEC sp_rename 'Reservations.SilinmeNedeni', 'ReddedilmeNedeni', 'COLUMN';
            ELSE
                ALTER TABLE Reservations ADD ReddedilmeNedeni nvarchar(300) NULL;
        END
        """;

    await context.Database.ExecuteSqlRawAsync(sql);
}

static async Task MigrateLegacyCarPhotosAsync(ApplicationDbContext context, IWebHostEnvironment environment)
{
    // Dosya sisteminde duran eski araç fotoğraflarını DB içine taşıyan geçiş adımı.
    var connection = context.Database.GetDbConnection();
    var shouldClose = connection.State != ConnectionState.Open;
    if (shouldClose)
    {
        await connection.OpenAsync();
    }

    try
    {
        var columnExistsCommand = connection.CreateCommand();
        columnExistsCommand.CommandText = "SELECT COL_LENGTH('Cars', 'FotoUrl')";
        var columnExistsValue = await columnExistsCommand.ExecuteScalarAsync();
        if (columnExistsValue is null or DBNull)
        {
            return;
        }

        var recordsCommand = connection.CreateCommand();
        recordsCommand.CommandText = """
            SELECT Id, FotoUrl
            FROM Cars
            WHERE FotoVerisi IS NULL AND FotoUrl IS NOT NULL
            """;

        await using var reader = await recordsCommand.ExecuteReaderAsync();
        var legacyRows = new List<(int Id, string FotoUrl)>();

        while (await reader.ReadAsync())
        {
            if (reader.IsDBNull(1))
            {
                continue;
            }

            legacyRows.Add((reader.GetInt32(0), reader.GetString(1)));
        }

        await reader.CloseAsync();

        foreach (var row in legacyRows)
        {
            // Dosya artık varsa ikili veri olarak saklanır; yoksa kayıt olduğu gibi bırakılır.
            var relativePath = row.FotoUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(environment.WebRootPath, relativePath);
            if (!File.Exists(fullPath))
            {
                continue;
            }

            var bytes = await File.ReadAllBytesAsync(fullPath);
            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };

            var updateCommand = connection.CreateCommand();
            updateCommand.CommandText = """
                UPDATE Cars
                SET FotoVerisi = @fotoVerisi,
                    FotoIcerikTuru = @fotoIcerikTuru
                WHERE Id = @id
                """;

            var fotoVerisiParameter = updateCommand.CreateParameter();
            fotoVerisiParameter.ParameterName = "@fotoVerisi";
            fotoVerisiParameter.Value = bytes;
            fotoVerisiParameter.DbType = DbType.Binary;
            updateCommand.Parameters.Add(fotoVerisiParameter);

            var fotoIcerikTuruParameter = updateCommand.CreateParameter();
            fotoIcerikTuruParameter.ParameterName = "@fotoIcerikTuru";
            fotoIcerikTuruParameter.Value = contentType;
            fotoIcerikTuruParameter.DbType = DbType.String;
            updateCommand.Parameters.Add(fotoIcerikTuruParameter);

            var idParameter = updateCommand.CreateParameter();
            idParameter.ParameterName = "@id";
            idParameter.Value = row.Id;
            idParameter.DbType = DbType.Int32;
            updateCommand.Parameters.Add(idParameter);

            await updateCommand.ExecuteNonQueryAsync();
        }
    }
    finally
    {
        if (shouldClose)
        {
            await connection.CloseAsync();
        }
    }
}

static async Task DropLegacyCarPhotoUrlColumnAsync(ApplicationDbContext context)
{
    // Tüm ekranlar ve controller artık DB fotoğrafı kullandığı için eski kolonu siliyoruz.
    const string sql = """
        IF COL_LENGTH('Cars', 'FotoUrl') IS NOT NULL
            ALTER TABLE Cars DROP COLUMN FotoUrl;
        """;

    await context.Database.ExecuteSqlRawAsync(sql);
}
