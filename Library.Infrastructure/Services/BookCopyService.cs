using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs;
using Library.Application.DTOs.BookCopy;
using Library.Application.Interfaces;
using Library.Core.Entities;

namespace Library.Application.Services
{
    public class BookCopyService : IBookCopyService
    {
        private readonly IBookCopyRepository _repository;

        public BookCopyService(IBookCopyRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BookCopyDto>> GetAllAsync()
        {
            var copies = await _repository.GetAllAsync();
            return copies.Select(c => new BookCopyDto
            {
                Id = c.Id,
                BookId = c.BookId,
                CopyNumber = c.CopyNumber,
                InventoryCode = c.InventoryCode,
                Status = c.Status,
                Location = c.Location
            });
        }

        public async Task<BookCopyDto?> GetByIdAsync(Guid id)
        {
            var copy = await _repository.GetByIdWithBookAsync(id);
            if (copy == null) return null;

            return new BookCopyDto
            {
                Id = copy.Id,
                BookId = copy.BookId,
                CopyNumber = copy.CopyNumber,
                InventoryCode = copy.InventoryCode,
                Status = copy.Status,
                Location = copy.Location,
                BookTitle = copy.Book?.Title
            };
        }

        public async Task<IEnumerable<BookCopyDto>> GetByBookIdAsync(Guid bookId)
        {
            var copies = await _repository.GetByBookIdAsync(bookId);
            return copies.Select(c => new BookCopyDto
            {
                Id = c.Id,
                BookId = c.BookId,
                CopyNumber = c.CopyNumber,
                InventoryCode = c.InventoryCode,
                Status = c.Status,
                Location = c.Location
            });
        }

        public async Task<Guid> CreateAsync(CreateBookCopyDto dto)
        {
            var copy = new BookCopy
            {
                BookId = dto.BookId,
                CopyNumber = dto.CopyNumber,
                InventoryCode = dto.InventoryCode,
                Status = dto.Status,
                Location = dto.Location
            };

            await _repository.AddAsync(copy);
            return copy.Id;
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateBookCopyDto dto)
        {
            var copy = await _repository.GetByIdAsync(id);
            if (copy == null) return false;

            copy.CopyNumber = dto.CopyNumber;
            copy.InventoryCode = dto.InventoryCode;
            copy.Status = dto.Status;
            copy.Location = dto.Location;
            copy.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(copy);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var copy = await _repository.GetByIdAsync(id);
            if (copy == null) return false;

            await _repository.DeleteAsync(copy);
            return true;
        }
    }
}
