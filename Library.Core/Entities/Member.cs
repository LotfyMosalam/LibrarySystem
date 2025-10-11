using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Library.Core.Enums;

namespace Library.Core.Entities
{
    public class Member : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [MaxLength(100)]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(320)]
        public string Email { get; set; } = null!;

        [MaxLength(50)]
        public string? Phone { get; set; }

        [MaxLength(1000)]
        public string? Address { get; set; }

        [Required]
        [MaxLength(50)]
        public string MembershipNumber { get; set; } = null!; 

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public MembershipStatus Status { get; set; } = MembershipStatus.Active;

        public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
    }
}

