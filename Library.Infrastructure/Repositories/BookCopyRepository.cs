using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class BookCopyRepository : GenericRepository<BookCopy>, IBookCopyRepository
    {
        private readonly LibraryDbContext _context;

        public BookCopyRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<BookCopy?> GetByIdWithBookAsync(Guid id)
        {
            return await _context.BookCopies
                .Include(bc => bc.Book)
                .FirstOrDefaultAsync(bc => bc.Id == id);
        }

        public async Task<IEnumerable<BookCopy>> GetByBookIdAsync(Guid bookId)
        {
            return await _context.BookCopies
                .Where(bc => bc.BookId == bookId)
                .ToListAsync();
        }
    }
}