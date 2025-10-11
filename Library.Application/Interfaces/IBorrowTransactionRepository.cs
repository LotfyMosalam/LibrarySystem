using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;

namespace Library.Application.Interfaces
{
    public interface IBorrowTransactionRepository : IGenericRepository<BorrowTransaction>
    {
        Task<IEnumerable<BorrowTransaction>> GetAllWithDetailsAsync();
        Task<BorrowTransaction?> GetByIdWithDetailsAsync(Guid id);
        Task<IEnumerable<BorrowTransaction>> GetActiveTransactionsAsync();
    }
}
