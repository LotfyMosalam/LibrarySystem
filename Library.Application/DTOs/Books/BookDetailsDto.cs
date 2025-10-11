using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Books
{
    public class BookDetailsDto : BookDto
    {
        public List<string>? CoverUrls { get; set; }
        public List<string>? CopyCodes { get; set; }
    }
}
