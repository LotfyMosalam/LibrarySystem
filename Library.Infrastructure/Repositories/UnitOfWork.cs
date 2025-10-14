using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;

namespace Library.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;

        public IBookRepository Books { get; } 
        public IGenericRepository<Member> Members { get; }
        public IGenericRepository<Author> Authors { get; }
        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Publisher> Publishers { get; }
        public IGenericRepository<Language> Languages { get; }
        public IGenericRepository<BorrowTransaction> BorrowTransactions { get; }
        public IGenericRepository<ActivityLog> ActivityLogs { get; }

        public LibraryDbContext Context => _context;

        public UnitOfWork(LibraryDbContext context)
        {
            _context = context;
            Books = new BookRepository(context); 
            Members = new GenericRepository<Member>(context);
            Authors = new GenericRepository<Author>(context);
            Categories = new GenericRepository<Category>(context);
            Publishers = new GenericRepository<Publisher>(context);
            Languages = new GenericRepository<Language>(context);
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
