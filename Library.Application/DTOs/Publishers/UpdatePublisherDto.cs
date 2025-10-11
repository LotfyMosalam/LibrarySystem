using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs.Publishers
{
    public class UpdatePublisherDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Address { get; set; }

        [MaxLength(250)]
        public string? Website { get; set; }
    }
}

