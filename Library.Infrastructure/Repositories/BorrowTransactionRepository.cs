using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Infrastructure.Repositories
{
    public class BorrowTransactionRepository : GenericRepository<BorrowTransaction>, IBorrowTransactionRepository
    {
        private readonly LibraryDbContext _context;
        public BorrowTransactionRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BorrowTransaction>> GetAllWithDetailsAsync()
        {
            return await _context.BorrowTransactions
                .Include(b => b.BookCopy)
                    .ThenInclude(c => c.Book)
                .Include(b => b.Member)
                .AsNoTracking()
                .OrderByDescending(b => b.BorrowedAt)
                .ToListAsync();
        }

        public async Task<BorrowTransaction?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.BorrowTransactions
                .Include(b => b.BookCopy)
                    .ThenInclude(c => c.Book)
                .Include(b => b.Member)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<BorrowTransaction>> GetActiveTransactionsAsync()
        {
            return await _context.BorrowTransactions
                .Include(b => b.BookCopy)
                    .ThenInclude(c => c.Book)
                .Include(b => b.Member)
                .Where(x => x.Status == Core.Enums.BorrowStatus.Borrowed)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

