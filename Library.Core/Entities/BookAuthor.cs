using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Entities
{
    public class BookAuthor
    {
        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;

        public Guid AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public string? Contribution { get; set; } 
        public int? AuthorOrder { get; set; } 
    }
}
