using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Books;

public interface IBookService
{
    Task<List<BookDto>> GetAllAsync();
    Task<BookDetailsDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateBookDto dto);
    Task<bool> UpdateAsync(UpdateBookDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<List<BookDto>> SearchAsync(string? title, string? author, string? category);
    Task<List<BookDto>> GetByStatusAsync(string status);
}

