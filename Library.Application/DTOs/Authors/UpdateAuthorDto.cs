using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs.Authors
{
    public class UpdateAuthorDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? LastName { get; set; }

        [MaxLength(5000)]
        public string? Biography { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }
}

