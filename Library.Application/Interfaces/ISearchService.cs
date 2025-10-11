using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Search;

namespace Library.Application.Interfaces
{
    public interface ISearchService
    {
        Task<IEnumerable<SearchResultDto>> AdvancedSearchAsync(SearchRequestDto request);
    }
}

