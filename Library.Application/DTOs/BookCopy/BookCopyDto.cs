using Library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.BookCopy
{
    public class BookCopyDto
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public int CopyNumber { get; set; }
        public string? InventoryCode { get; set; }
        public BookCopyStatus Status { get; set; }
        public string? Location { get; set; }

        // Optional: Include book title for display
        public string? BookTitle { get; set; }
    }

}
