using Library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.BookCopy
{
    public class CreateBookCopyDto
    {
        public Guid BookId { get; set; }
        public int CopyNumber { get; set; } = 1;
        public string? InventoryCode { get; set; }
        public BookCopyStatus Status { get; set; } = BookCopyStatus.In;
        public string? Location { get; set; }
    }
}
