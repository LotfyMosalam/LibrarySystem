using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Books
{
    public class BookDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Edition { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
        public string? Summary { get; set; }
        public string Status { get; set; } = "In";

        public string? PublisherName { get; set; }
        public string? Language { get; set; }
        public List<string>? Authors { get; set; }
        public List<string>? Categories { get; set; }
    }
}
