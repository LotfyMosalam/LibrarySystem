using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Search;
using Library.Application.Interfaces;

namespace Library.Infrastructure.Services
{
    public class SearchService : ISearchService
    {
        private readonly ISearchRepository _searchRepo;

        public SearchService(ISearchRepository searchRepo)
        {
            _searchRepo = searchRepo;
        }

        public async Task<IEnumerable<SearchResultDto>> AdvancedSearchAsync(SearchRequestDto request)
        {
            var books = await _searchRepo.SearchBooksAsync(
                request.Title,
                request.AuthorName,
                request.CategoryName,
                request.Status
            );

            return books.Select(b => new SearchResultDto
            {
                BookId = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Publisher = b.Publisher?.Name,
                Authors = b.BookAuthors.Select(a =>
                    $"{a.Author.FirstName} {a.Author.LastName}").ToList(),
                Categories = b.BookCategories.Select(c => c.Category.Name).ToList(),
                Status = b.Status
            }).ToList();
        }
    }
}

