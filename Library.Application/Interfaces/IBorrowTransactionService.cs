using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Borrowings;

namespace Library.Application.Interfaces
{
    public interface IBorrowTransactionService
    {
        Task<IEnumerable<BorrowTransactionDto>> GetAllAsync();
        Task<IEnumerable<BorrowTransactionDto>> GetActiveAsync();
        Task<BorrowTransactionDto?> GetByIdAsync(Guid id);
        Task<BorrowTransactionDto?> CreateBorrowAsync(CreateBorrowTransactionDto dto, string processedByUserId);
        Task<bool> ReturnBookAsync(ReturnBorrowTransactionDto dto, string processedByUserId);

    }
}
