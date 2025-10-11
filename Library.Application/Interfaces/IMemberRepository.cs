using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;

namespace Library.Application.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithBorrowHistoryAsync(Guid id);
        Task<Member?> GetByMembershipNumberAsync(string membershipNumber);
        Task<Member?> DeleteMemberAsync(Guid id);
    }
}
