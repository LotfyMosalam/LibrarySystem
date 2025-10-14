using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;

namespace Library.Application.Interfaces
{
    public interface IBookCopyRepository : IGenericRepository<BookCopy>
    {
        Task<BookCopy?> GetByIdWithBookAsync(Guid id);
        Task<IEnumerable<BookCopy>> GetByBookIdAsync(Guid bookId);
    }
}

