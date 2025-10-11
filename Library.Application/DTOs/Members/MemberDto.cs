using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.DTOs.Members
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string MembershipNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime JoinedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}