using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Core.Enums;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> SearchAsync(string? title, string? author, string? category)
        {
            var query = _context.Books
                .Include(b => b.BookAuthors).ThenInclude(a => a.Author)
                .Include(b => b.BookCategories).ThenInclude(c => c.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => b.BookAuthors.Any(a =>
                    (a.Author.FirstName + " " + a.Author.LastName).Contains(author)));

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(b => b.BookCategories.Any(c =>
                    c.Category.Name.Contains(category)));

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetByStatusAsync(string status)
        {
            if (!Enum.TryParse<BookStatus>(status, true, out var parsedStatus))
                return Enumerable.Empty<Book>();

            return await _context.Books
                .Include(b => b.BookAuthors).ThenInclude(a => a.Author)
                .Where(b => b.Status == parsedStatus)
                .ToListAsync();
        }


        public async Task<Book?> GetDetailsByIdAsync(Guid id)
        {
            return await _context.Books
                .Include(b => b.BookAuthors).ThenInclude(a => a.Author)
                .Include(b => b.BookCategories).ThenInclude(c => c.Category)
                .Include(b => b.Publisher)
                .Include(b => b.Language)
                .Include(b => b.Covers)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
