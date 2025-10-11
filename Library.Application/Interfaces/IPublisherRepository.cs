using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;

namespace Library.Application.Interfaces
{
    public interface IPublisherRepository : IGenericRepository<Publisher>
    {
        Task<Publisher?> GetByIdWithBooksAsync(Guid id);
        Task<IEnumerable<Publisher>> GetAllWithBooksAsync();
    }
}

