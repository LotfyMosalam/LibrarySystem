using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Books
{
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Edition { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
        public string? Summary { get; set; }
        public string? Status { get; set; } = "In";

        public Guid? PublisherId { get; set; }
        public Guid? LanguageId { get; set; }

        public List<Guid>? AuthorIds { get; set; }
        public List<Guid>? CategoryIds { get; set; }
    }
}

