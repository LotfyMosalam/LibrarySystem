using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Transactions
{
    public class BorrowTransactionDto
    {
        public Guid Id { get; set; }

        public Guid BookCopyId { get; set; }
        public string? BookTitle { get; set; }

        public Guid MemberId { get; set; }
        public string? MemberName { get; set; }

        public DateTime BorrowedAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }

        public string Status { get; set; } = string.Empty;

        public decimal? FineAmount { get; set; }
        public string? Notes { get; set; }
    }
}

