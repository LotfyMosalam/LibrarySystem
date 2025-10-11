using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Library.Core.Enums;

namespace Library.Application.DTOs.Borrowings
{
    public class BorrowTransactionDto
    {
        public Guid Id { get; set; }
        public Guid BookCopyId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public Guid MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string? ProcessedByUserId { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public BorrowStatus Status { get; set; }
        public decimal? FineAmount { get; set; }
        public string? Notes { get; set; }
    }
}

