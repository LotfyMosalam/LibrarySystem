using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Enums;

namespace Library.Application.DTOs.Search
{
    public class SearchRequestDto
    {
        public string? Title { get; set; }
        public string? AuthorName { get; set; }
        public string? CategoryName { get; set; }
        public BookStatus? Status { get; set; }
    }
}

