using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        private static readonly string[] Roles = new[] { "Administrator", "Librarian", "Staff" };

        public static async Task SeedAsync(IServiceProvider services, string adminEmail, string adminPassword)
        {
            using var scope = services.CreateScope();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<LibraryRole>>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<LibraryUser>>();

            foreach (var role in Roles)
            {
                if (!await roleMgr.RoleExistsAsync(role))
                {
                    await roleMgr.CreateAsync(new LibraryRole { Name = role });
                }
            }

            var adminUser = await userMgr.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new LibraryUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "System Administrator"
                };

                var result = await userMgr.CreateAsync(adminUser, adminPassword);
                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                await userMgr.AddToRoleAsync(adminUser, "Administrator");
            }
        }
    }
}
