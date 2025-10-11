using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Enums;

namespace Library.Core.Entities
{
    public class BookCopy : BaseEntity
    {
        public Guid BookId { get; set; }

        public Book Book { get; set; } = null!;

        public int CopyNumber { get; set; } = 1;

        public string? InventoryCode { get; set; }

        public BookCopyStatus Status { get; set; } = BookCopyStatus.In;

        public string? Location { get; set; }

        public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
    }
}

