using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs.Borrowings
{
    public class ReturnBorrowTransactionDto
    {
        [Required]
        public Guid TransactionId { get; set; }

        public decimal? FineAmount { get; set; }

        public string? Notes { get; set; }
    }
}

