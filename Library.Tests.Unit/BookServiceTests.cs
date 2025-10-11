using AutoMapper;
using FluentValidation;
using Library.Application.DTOs.Auth;
using Library.Application.DTOs.Books;
using Library.Application.Interfaces;
using Library.Application.Mappings;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Library.Tests.Unit
{
    public class BookServiceTests : IDisposable
    {
        private readonly LibraryDbContext _context;
        private readonly IMapper _mapper;
        private readonly UnitOfWork _unitOfWork;
        private readonly BookService _service;

        public BookServiceTests()
        {
            
            var options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseInMemoryDatabase($"LibTest_{Guid.NewGuid()}")
                .Options;

            _context = new LibraryDbContext(options);

            
            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<BookDto>(It.IsAny<Book>())).Returns(new BookDto());
            _mapper = mapperMock.Object;

            
            _unitOfWork = new UnitOfWork(_context);

            
            var createValidator = new InlineValidator<CreateBookDto>();
            createValidator.RuleFor(x => x.Title).NotEmpty();

            var updateValidator = new InlineValidator<UpdateBookDto>();
            updateValidator.Include(createValidator);
            updateValidator.RuleFor(x => x.Id).NotEmpty();

            
            var logger = new TestActivityLogger(_context);

            
            _service = new BookService(_unitOfWork, _mapper, createValidator, updateValidator, logger, _context);

            
            SeedData().GetAwaiter().GetResult();
        }

        private async Task SeedData()
        {
            var author = new Author { FirstName = "John", LastName = "Doe" };
            var publisher = new Publisher { Name = "Acme Pub" };
            var lang = new Language { Name = "English", IsoCode = "en" };

            var book = new Book
            {
                Title = "Unit Testing 101",
                ISBN = "ISBN-1111",
                Publisher = publisher,
                Language = lang
            };

            _context.Authors.Add(author);
            _context.Publishers.Add(publisher);
            _context.Languages.Add(lang);
            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            _context.BookAuthors.Add(new BookAuthor { AuthorId = author.Id, BookId = book.Id });
            await _context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsBooks()
        {
            var list = await _service.GetAllAsync();

            Assert.NotEmpty(list);
            Assert.Contains(list, b => b.Title.Contains("Unit Testing"));
        }

        [Fact]
        public async Task CreateAsync_CreatesBook()
        {
            var dto = new CreateBookDto
            {
                Title = "New Book",
                ISBN = "ISBN-2222"
            };

            var created = await _service.CreateAsync(dto);

            Assert.NotNull(created);
            Assert.Equal("New Book", created.Title);

            var stored = await _context.Books.FirstOrDefaultAsync(b => b.Title == "New Book");
            Assert.NotNull(stored);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        
        private class TestActivityLogger : IActivityLogger
        {
            private readonly LibraryDbContext _ctx;
            public TestActivityLogger(LibraryDbContext ctx) => _ctx = ctx;

            public async Task<IEnumerable<ActivityLogDto>> GetByUserIdAsync(string userId)
            {
                var logs = await _ctx.ActivityLogs
                    .Where(l => l.UserId == userId)
                    .ToListAsync();

                return logs.Select(l => new ActivityLogDto
                {
                    Id = l.Id,
                    Action = l.Action,
                    EntityType = l.EntityType,
                    Metadata = l.Metadata,
                    PerformedAt = l.PerformedAt
                });
            }

            public async Task LogAsync(string userId, string action, string entity, string metadata)
            {
                await _ctx.ActivityLogs.AddAsync(new ActivityLog
                {
                    Action = action,
                    EntityType = entity,
                    Metadata = metadata,
                    PerformedAt = DateTime.UtcNow,
                    UserId = userId
                });
                await _ctx.SaveChangesAsync();
            }
        }
    }
}
