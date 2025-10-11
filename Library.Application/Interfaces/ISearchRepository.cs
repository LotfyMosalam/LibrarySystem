using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;
using Library.Core.Enums;

namespace Library.Application.Interfaces
{
    public interface ISearchRepository
    {
        Task<IEnumerable<Book>> SearchBooksAsync(string? title, string? author, string? category, BookStatus? status);
    }
}

