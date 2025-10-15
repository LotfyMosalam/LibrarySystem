using Library.Application.Interfaces;
using Library.Application.Mappings;
using Library.Application.Services;
using Library.Infrastructure.Identity;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // ---------- Database ----------
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Database connection string is missing!");

            services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly(typeof(LibraryDbContext).Assembly.FullName)));

            // ---------- Identity ----------
            services.AddIdentityCore<LibraryUser>()
                    .AddRoles<LibraryRole>()
                    .AddEntityFrameworkStores<LibraryDbContext>();

            services.AddIdentityServices(configuration);

            services.AddAutoMapper(typeof(MappingProfile));

            // ---------- Repositories ----------
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IActivityLogRepository, ActivityLogRepository>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IMemberRepository, MemberRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IBorrowTransactionRepository, BorrowTransactionRepository>();
            services.AddScoped<IBookCopyRepository, BookCopyRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IPublisherRepository, PublisherRepository>();
            services.AddScoped<ISearchRepository, SearchRepository>();
            services.AddScoped<IBookCopyRepository, BookCopyRepository>();
            services.AddScoped<ILanguageRepository, LanguageRepository>();

            // ---------- Services ----------
            services.AddScoped<IActivityLogger, ActivityLogger>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IMemberService, MemberService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBorrowTransactionService, BorrowTransactionService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IPublisherService, PublisherService>();
            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<IBookCopyService, BookCopyService>();
            services.AddScoped<ILanguageService, LanguageService>();

            return services;
        }
    }
}
