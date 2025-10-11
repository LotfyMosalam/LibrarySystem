using Library.Infrastructure.Identity;
using Library.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure.Identity
{
    public static class IdentityServiceRegistration
    {
        public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentityCore<LibraryUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<LibraryRole>()
            .AddEntityFrameworkStores<LibraryDbContext>();

            services.AddScoped<SignInManager<LibraryUser>>();

            services.AddScoped<IUserTwoFactorTokenProvider<LibraryUser>, DataProtectorTokenProvider<LibraryUser>>();

            return services;
        }
    }
}
