using Library.Application.DTOs.Members;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Core.Enums;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Library.Application.DTOs.Transactions;

namespace Library.Infrastructure.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly LibraryDbContext _context;
        private readonly IActivityLogger _logger;

        public MemberService(IMemberRepository memberRepo, LibraryDbContext context, IActivityLogger logger)
        {
            _memberRepo = memberRepo;
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MemberDto>> GetAllAsync()
        {
            var members = await _memberRepo.GetAllAsync();
            return members.Select(m => new MemberDto
            {
                Id = m.Id,
                MembershipNumber = m.MembershipNumber,
                FullName = $"{m.FirstName} {m.LastName}",
                Email = m.Email,
                Phone = m.Phone,
                Address = m.Address,
                JoinedAt = m.JoinedAt,
                Status = m.Status.ToString()
            }).ToList();
        }

        public async Task<MemberDetailsDto?> GetByIdAsync(Guid id)
        {
            var member = await _memberRepo.GetMemberWithBorrowHistoryAsync(id);
            if (member == null) return null;

            return new MemberDetailsDto
            {
                Id = member.Id,
                MembershipNumber = member.MembershipNumber,
                FullName = $"{member.FirstName} {member.LastName}",
                Email = member.Email,
                Phone = member.Phone,
                Address = member.Address,
                JoinedAt = member.JoinedAt,
                Status = member.Status.ToString(),
                BorrowHistory = member.BorrowTransactions.Select(bt => new BorrowTransactionDto
                {
                    Id = bt.Id,
                    BookTitle = bt.BookCopy.Book.Title,
                    BorrowedAt = bt.BorrowedAt,
                    ReturnedAt = bt.ReturnedAt,
                }).ToList()
            };
        }

        public async Task<MemberDto> CreateAsync(CreateMemberDto dto)
        {
            var count = await _context.Members.CountAsync() + 1;
            var memberNumber = $"M-{count:D4}";

            var member = new Member
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                MembershipNumber = memberNumber,
                Status = MembershipStatus.Active
            };

            await _memberRepo.AddAsync(member);
            await _context.SaveChangesAsync();
            await _logger.LogAsync("system", "Create", "Member", $"Created {member.MembershipNumber}");

            return new MemberDto
            {
                Id = member.Id,
                MembershipNumber = member.MembershipNumber,
                FullName = $"{member.FirstName} {member.LastName}",
                Email = member.Email,
                Phone = member.Phone,
                Address = member.Address,
                JoinedAt = member.JoinedAt,
                Status = member.Status.ToString()
            };
        }

        public async Task<bool> UpdateAsync(UpdateMemberDto dto)
        {
            var member = await _memberRepo.GetByIdAsync(dto.Id);
            if (member == null) return false;

            member.FirstName = dto.FirstName;
            member.LastName = dto.LastName;
            member.Email = dto.Email;
            member.Phone = dto.Phone;
            member.Address = dto.Address;

            _memberRepo.Update(member);
            await _context.SaveChangesAsync();
            await _logger.LogAsync("system", "Update", "Member", $"Updated {member.MembershipNumber}");
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var member = await _memberRepo.GetByIdAsync(id);
            if (member == null) return false;

            await _memberRepo.DeleteMemberAsync(id);
            await _context.SaveChangesAsync();
            await _logger.LogAsync("system", "Delete", "Member", $"Deleted {member.MembershipNumber}");
            return true;
        }

    }
}
