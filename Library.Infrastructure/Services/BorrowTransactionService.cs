using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Application.DTOs.Borrowings;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Core.Enums;

namespace Library.Infrastructure.Services
{
    public class BorrowTransactionService : IBorrowTransactionService
    {
        private readonly IBorrowTransactionRepository _borrowRepo;
        private readonly IBookCopyRepository _bookCopyRepo;
        private readonly IMemberRepository _memberRepo;

        public BorrowTransactionService(
            IBorrowTransactionRepository borrowRepo,
            IBookCopyRepository bookCopyRepo,
            IMemberRepository memberRepo)
        {
            _borrowRepo = borrowRepo;
            _bookCopyRepo = bookCopyRepo;
            _memberRepo = memberRepo;
        }

        public async Task<IEnumerable<BorrowTransactionDto>> GetAllAsync()
        {
            var list = await _borrowRepo.GetAllWithDetailsAsync();
            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<BorrowTransactionDto>> GetActiveAsync()
        {
            var list = await _borrowRepo.GetActiveTransactionsAsync();
            return list.Select(MapToDto);
        }

        public async Task<BorrowTransactionDto?> GetByIdAsync(Guid id)
        {
            var t = await _borrowRepo.GetByIdWithDetailsAsync(id);
            return t == null ? null : MapToDto(t);
        }

        public async Task<BorrowTransactionDto?> CreateBorrowAsync(CreateBorrowTransactionDto dto, string processedByUserId)
        {
            var member = await _memberRepo.GetByIdAsync(dto.MemberId);
            var bookCopy = await _bookCopyRepo.GetByIdWithBookAsync(dto.BookCopyId);

            if (member == null || bookCopy == null)
                throw new Exception("Invalid Member or Book Copy");

            
            if (bookCopy.Status == BookCopyStatus.Out)
                throw new Exception("Book copy is already borrowed.");

            var entity = new BorrowTransaction
            {
                Id = Guid.NewGuid(),
                MemberId = dto.MemberId,
                BookCopyId = dto.BookCopyId,
                BorrowedAt = DateTime.UtcNow,
                DueAt = dto.DueAt,
                Notes = dto.Notes,
                Status = BorrowStatus.Borrowed,
                ProcessedByUserId = processedByUserId
            };

            await _borrowRepo.AddAsync(entity);

            bookCopy.Status = BookCopyStatus.Out;
            await _bookCopyRepo.UpdateAsync(bookCopy);

            return MapToDto(entity);
        }

        public async Task<bool> ReturnBookAsync(ReturnBorrowTransactionDto dto, string processedByUserId)
        {
            var entity = await _borrowRepo.GetByIdWithDetailsAsync(dto.TransactionId);
            if (entity == null) return false;

            entity.ReturnedAt = DateTime.UtcNow;
            entity.Status = BorrowStatus.Returned;
            entity.FineAmount = dto.FineAmount;
            entity.Notes = dto.Notes;
            entity.ProcessedByUserId = processedByUserId;

            await _borrowRepo.UpdateAsync(entity);

            var bookCopy = await _bookCopyRepo.GetByIdAsync(entity.BookCopyId);
            if (bookCopy != null)
            {
                bookCopy.Status = BookCopyStatus.In;
                await _bookCopyRepo.UpdateAsync(bookCopy);
            }

            return true;
        }

        private BorrowTransactionDto MapToDto(BorrowTransaction entity)
        {
            return new BorrowTransactionDto
            {
                Id = entity.Id,
                BookCopyId = entity.BookCopyId,
                BookTitle = entity.BookCopy?.Book?.Title ?? string.Empty,
                MemberId = entity.MemberId,
                MemberName = $"{entity.Member?.FirstName} {entity.Member?.LastName}".Trim(),
                ProcessedByUserId = entity.ProcessedByUserId,
                BorrowedAt = entity.BorrowedAt,
                DueAt = entity.DueAt,
                ReturnedAt = entity.ReturnedAt,
                Status = entity.Status,
                FineAmount = entity.FineAmount,
                Notes = entity.Notes
            };
        }
    }
}
