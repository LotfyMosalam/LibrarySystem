using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Core.Entities
{
    public class BookCover : BaseEntity
    {
        [Required]
        [MaxLength(2000)]
        public string Url { get; set; } = null!; 

        public bool IsPrimary { get; set; } = false;

        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;
    }
}
