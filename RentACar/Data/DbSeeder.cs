using Microsoft.AspNetCore.Identity;
using RentACar.Models;

namespace RentACar.Data
{
    // Uygulama acilisinda sadece temel rolleri olusturur.
    public static class DbSeeder
    {
        private static readonly string[] DefaultRoles = ["Admin", "Yonetici", "Kullanici"];

        public static async Task SeedAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _ = context;
            _ = userManager;

            foreach (var roleName in DefaultRoles)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                await roleManager.CreateAsync(new IdentityRole
                {
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });
            }
        }
    }
}
