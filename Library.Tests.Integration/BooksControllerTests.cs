using Library.Api;
using Library.Application.DTOs.Books;
using Library.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace Library.Tests.Integration
{
    public class BooksControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public BooksControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<LibraryDbContext>));
                    if (descriptor != null) services.Remove(descriptor);

                    services.AddDbContext<LibraryDbContext>(options =>
                    {
                        options.UseSqlite("DataSource=:memory:");
                    });
                });
            });
        }

        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            using var scope = _factory.Services.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            ctx.Database.OpenConnection();
            ctx.Database.EnsureCreated();

            
            ctx.Books.Add(new Core.Entities.Book { Title = "Integration Book", ISBN = "I-0001" });
            await ctx.SaveChangesAsync();

            var client = _factory.CreateClient();

            var res = await client.GetAsync("/api/Books");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);

            var books = await res.Content.ReadFromJsonAsync<BookDto[]>();
            Assert.NotNull(books);
            Assert.Contains(books, b => b.Title.Contains("Integration Book"));
        }
    }
}
