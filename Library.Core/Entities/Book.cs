using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Library.Core.Enums;

namespace Library.Core.Entities
{
    public class Book : BaseEntity
    {
        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = null!;

        [MaxLength(500)]
        public string? Subtitle { get; set; }

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [MaxLength(100)]
        public string? Edition { get; set; }

        public int? PublicationYear { get; set; }

        [MaxLength(2000)]
        public string? Summary { get; set; }

        public int? PageCount { get; set; }

        public Guid? PublisherId { get; set; }
        public Publisher? Publisher { get; set; }

        public Guid? LanguageId { get; set; }
        public Language? Language { get; set; }

        public BookStatus Status { get; set; } = BookStatus.Available;

        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
        public ICollection<BookCover> Covers { get; set; } = new List<BookCover>();
        public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    }
}
