using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieApi.Core.Entities;

namespace MovieApi.Data.Extensions
{
    public static class SeedIdentityExtensions
    {
        /// <summary>
        /// Skapar rollerna Admin och User samt ett admin-konto om de saknas.
        /// Uppgifterna för admin läses från AdminUser i konfigurationen.
        /// </summary>
        public static async Task SeedIdentityAsync(this IServiceProvider services, IConfiguration configuration)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            // 1. Rollerna. Skapas bara om de inte redan finns.
            string[] roles = ["Admin", "User"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new ApplicationRole(role));
            }

            // 2. Läs admin-uppgifterna. Saknas de hoppar vi över admin-kontot.
            var email = configuration["AdminUser:Email"];
            var password = configuration["AdminUser:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            // 3. Skapa admin-kontot om det inte finns
            var admin = await userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "Administratör"
                };

                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Kunde inte skapa admin-kontot: {errors}");
                }
            }

            // 4. Se till att kontot har Admin-rollen
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}