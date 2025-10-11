using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Books
{
    public class UpdateBookDto : CreateBookDto
    {
        public Guid Id { get; set; }
    }
}

