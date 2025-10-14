using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Core.Enums;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Language)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Include(b => b.Covers)
                .Include(b => b.Copies)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Language)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Include(b => b.Covers)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
        }

        public async Task DeleteAsync(Book book)
        {
            _context.Books.Remove(book);
        }

        public async Task<List<Book>> SearchAsync(string? title, string? author, string? category)
        {
            var query = _context.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => b.BookAuthors.Any(ba => ba.Author.FirstName.Contains(author)));

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(b => b.BookCategories.Any(bc => bc.Category.Name.Contains(category)));

            return await query.ToListAsync();
        }

        public async Task<List<Book>> GetByStatusAsync(BookStatus status)
        {
            return await _context.Books.Where(b => b.Status == status).ToListAsync();
        }
    }

}

