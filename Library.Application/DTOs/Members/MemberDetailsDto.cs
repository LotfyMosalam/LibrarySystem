using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Library.Application.DTOs.Transactions;

namespace Library.Application.DTOs.Members
{
    public class MemberDetailsDto : MemberDto
    {
        public List<BorrowTransactionDto> BorrowHistory { get; set; } = new();
    }
}