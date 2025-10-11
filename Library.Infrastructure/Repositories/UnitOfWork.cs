using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Repositories;

namespace Library.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;

        public IBookRepository Books { get; } 
        public IGenericRepository<Member> Members { get; }
        public IGenericRepository<BorrowTransaction> BorrowTransactions { get; }
        public IGenericRepository<ActivityLog> ActivityLogs { get; }

        public LibraryDbContext Context => _context;

        public UnitOfWork(LibraryDbContext context)
        {
            _context = context;
            Books = new BookRepository(context); 
            Members = new GenericRepository<Member>(context);
            BorrowTransactions = new GenericRepository<BorrowTransaction>(context);
            ActivityLogs = new GenericRepository<ActivityLog>(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
