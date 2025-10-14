using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;

namespace Library.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        
        IBookRepository Books { get; }
        IGenericRepository<Member> Members { get; }
        IGenericRepository<Author> Authors { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Publisher> Publishers { get; }
        IGenericRepository<Language> Languages { get; }
        IGenericRepository<BorrowTransaction> BorrowTransactions { get; }
        IGenericRepository<ActivityLog> ActivityLogs { get; }

        Task<int> SaveChangesAsync();
        

    }
}

