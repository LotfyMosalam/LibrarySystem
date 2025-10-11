using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Core.Enums;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class SearchRepository : ISearchRepository
    {
        private readonly LibraryDbContext _context;

        public SearchRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string? title, string? author, string? category, BookStatus? status)
        {
            var query = _context.Books
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => b.BookAuthors.Any(a =>
                    (a.Author.FirstName + " " + (a.Author.LastName ?? "")).Contains(author)));

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(b => b.BookCategories.Any(c =>
                    c.Category.Name.Contains(category)));

            if (status.HasValue)
                query = query.Where(b => b.Status == status.Value);

            return await query.AsNoTracking().ToListAsync();
        }
    }
}

