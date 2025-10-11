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
        IGenericRepository<BorrowTransaction> BorrowTransactions { get; }
        IGenericRepository<ActivityLog> ActivityLogs { get; }

        Task<int> SaveChangesAsync();
        

    }
}

