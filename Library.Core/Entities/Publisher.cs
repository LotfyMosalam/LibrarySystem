using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Core.Entities
{
    public class Publisher : BaseEntity
    {
        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = null!;

        [MaxLength(1000)]
        public string? Address { get; set; }

        [MaxLength(250)]
        public string? Website { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
