using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Library.Core.Entities
{
    public class Author : BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string FirstName { get; set; } = null!;

        [MaxLength(150)]
        public string? LastName { get; set; }

        [MaxLength(5000)]
        public string? Biography { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}
