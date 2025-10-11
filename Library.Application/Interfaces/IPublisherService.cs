using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Publishers;

namespace Library.Application.Interfaces
{
    public interface IPublisherService
    {
        Task<IEnumerable<PublisherDto>> GetAllAsync();
        Task<PublisherDto?> GetByIdAsync(Guid id);
        Task<PublisherDto> CreateAsync(CreatePublisherDto dto);
        Task<bool> UpdateAsync(UpdatePublisherDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}

