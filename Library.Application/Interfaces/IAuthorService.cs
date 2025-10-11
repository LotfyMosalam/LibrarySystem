using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Authors;

namespace Library.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(Guid id);
        Task<AuthorDto> CreateAsync(CreateAuthorDto dto);
        Task<bool> UpdateAsync(UpdateAuthorDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}

