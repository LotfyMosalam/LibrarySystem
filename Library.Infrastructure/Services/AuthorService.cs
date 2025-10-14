using Library.Application.DTOs.Authors;
using Library.Application.Interfaces;
using Library.Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Infrastructure.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;
        
        public AuthorService(IAuthorRepository repo, IUnitOfWork unit)
        {
            _repo = repo;
        }


        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _repo.GetAllWithBooksAsync();
            return authors.Select(MapToDto).ToList();
        }


        public async Task<AuthorDto?> GetByIdAsync(Guid id)
        {
            var author = await _repo.GetByIdWithBooksAsync(id);
            return author == null ? null : MapToDto(author);
        }


        public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
        {
            var author = new Author
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Biography = dto.Biography,
                DateOfBirth = dto.DateOfBirth
            };

            await _repo.AddAsync(author);
            await _repo.SaveChangesAsync();
            return MapToDto(author);
        }

        public async Task<bool> UpdateAsync(UpdateAuthorDto dto)
        {
            var author = await _repo.GetByIdAsync(dto.Id);
            if (author == null) return false;

            author.FirstName = dto.FirstName;
            author.LastName = dto.LastName;
            author.Biography = dto.Biography;
            author.DateOfBirth = dto.DateOfBirth;

            await _repo.UpdateAsync(author);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var author = await _repo.GetByIdAsync(id);
            if (author == null) return false;

            await _repo.DeleteAsync(author);
            await _repo.SaveChangesAsync();
            return true;
        }

        private AuthorDto MapToDto(Author entity)
        {
            return new AuthorDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Biography = entity.Biography,
                DateOfBirth = entity.DateOfBirth,
                Books = entity.BookAuthors
                    .Select(ba => ba.Book.Title)
                    .ToList()
            };
        }
    }
}

