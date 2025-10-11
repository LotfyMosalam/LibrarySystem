using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Books;

namespace Library.Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDetailsDto?> GetByIdAsync(Guid id);
        Task<BookDetailsDto?> CreateAsync(CreateBookDto dto);
        Task<bool> UpdateAsync(UpdateBookDto dto);
        Task<bool> DeleteAsync(Guid id);

        Task<IEnumerable<BookDto>> SearchAsync(string? title, string? author, string? category);
        Task<IEnumerable<BookDto>> GetByStatusAsync(string status);
    }
}
