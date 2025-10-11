using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly LibraryDbContext _context;

        public MemberRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Member?> GetMemberWithBorrowHistoryAsync(Guid id)
        {
            return await _context.Members
                .Include(m => m.BorrowTransactions)
                    .ThenInclude(bt => bt.BookCopy)
                        .ThenInclude(bc => bc.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member?> GetByMembershipNumberAsync(string membershipNumber)
        {
            return await _context.Members
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MembershipNumber == membershipNumber);
        }

        public async Task<Member?> DeleteMemberAsync(Guid id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
                return null;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return member;
        }

    }
}

