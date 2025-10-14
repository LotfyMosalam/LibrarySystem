using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Library.Core.Entities
{
    // Represents an author entity in the library system.
    public class Author : BaseEntity
    {
        // The author's first name (required, maximum length 150 characters).
        [Required]
        [MaxLength(150)]
        public string FirstName { get; set; } = null!;

        // The author's last name (optional, maximum length 150 characters).
        [MaxLength(150)]
        public string? LastName { get; set; }

        // A short biography or description of the author (optional, up to 5000 characters).
        [MaxLength(5000)]
        public string? Biography { get; set; }

        // The date of birth of the author (optional).
        public DateTime? DateOfBirth { get; set; }

        // Navigation property that represents the relationship between authors and books (many-to-many).
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}
