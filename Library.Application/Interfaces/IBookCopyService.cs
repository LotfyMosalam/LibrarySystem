using Library.Application.DTOs;
using Library.Application.DTOs.BookCopy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Interfaces
{
    public interface IBookCopyService
    {
        Task<IEnumerable<BookCopyDto>> GetAllAsync();
        Task<BookCopyDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<BookCopyDto>> GetByBookIdAsync(Guid bookId);
        Task<Guid> CreateAsync(CreateBookCopyDto dto);
        Task<bool> UpdateAsync(Guid id, UpdateBookCopyDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
