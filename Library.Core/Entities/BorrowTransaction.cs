using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Library.Core.Entities
{
    public class BorrowTransaction : BaseEntity
    {
        public Guid BookCopyId { get; set; }
        public BookCopy BookCopy { get; set; } = null!;

        
        public Guid MemberId { get; set; }
        public Member Member { get; set; } = null!;

        
        public string? ProcessedByUserId { get; set; }

        
        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }

        
        public BorrowStatus Status { get; set; } = BorrowStatus.Borrowed;

        
        public decimal? FineAmount { get; set; }
        public string? Notes { get; set; }
    }
}
