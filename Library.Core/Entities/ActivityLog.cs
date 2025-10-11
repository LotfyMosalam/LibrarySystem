using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Core.Entities
{
    public class ActivityLog : BaseEntity
    {
        
        [MaxLength(450)]
        public string? UserId { get; set; }

        [Required]
        [MaxLength(250)]
        public string Action { get; set; } = null!; 

        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(250)]
        public string? EntityType { get; set; } 

        [MaxLength(100)]
        public string? EntityId { get; set; } 

        public string? Metadata { get; set; }

        [MaxLength(45)]
        public string? IpAddress { get; set; }
    }
}

