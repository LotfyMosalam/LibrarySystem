using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;

namespace Library.Application.Interfaces
{
    public interface IAuthorRepository : IGenericRepository<Author>
    {
        Task<Author?> GetByIdWithBooksAsync(Guid id);
        Task<IEnumerable<Author>> GetAllWithBooksAsync();
        Task<int> SaveChangesAsync();
    }
}

