using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs.Borrowings
{
    public class CreateBorrowTransactionDto
    {
        [Required]
        public Guid BookCopyId { get; set; }

        [Required]
        public Guid MemberId { get; set; }

        [Required]
        public DateTime DueAt { get; set; }

        public string? Notes { get; set; }
    }
}
