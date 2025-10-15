using Library.Application.DTOs;
using Library.Application.DTOs.Languages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Interfaces
{
    public interface ILanguageService
    {
        Task<IEnumerable<LanguageDto>> GetAllAsync();
        Task<LanguageDto?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateLanguageDto dto);
        Task<bool> UpdateAsync(Guid id, UpdateLanguageDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
