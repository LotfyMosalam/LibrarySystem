using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Auth
{
    public class ActivityLogDto
    {
        public Guid Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public DateTime PerformedAt { get; set; }
        public string? IpAddress { get; set; }
        public string? Metadata { get; set; }
    }
}

