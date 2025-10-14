using Library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.BookCopy
{
    public class UpdateBookCopyDto
    {
        public int CopyNumber { get; set; }
        public string? InventoryCode { get; set; }
        public BookCopyStatus Status { get; set; }
        public string? Location { get; set; }
    }
}
