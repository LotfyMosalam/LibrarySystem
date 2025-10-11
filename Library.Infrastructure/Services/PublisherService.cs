using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs.Publishers;
using Library.Application.Interfaces;
using Library.Core.Entities;

namespace Library.Infrastructure.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherRepository _repo;

        public PublisherService(IPublisherRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PublisherDto>> GetAllAsync()
        {
            var publishers = await _repo.GetAllWithBooksAsync();
            return publishers.Select(MapToDto).ToList();
        }

        public async Task<PublisherDto?> GetByIdAsync(Guid id)
        {
            var publisher = await _repo.GetByIdWithBooksAsync(id);
            return publisher == null ? null : MapToDto(publisher);
        }

        public async Task<PublisherDto> CreateAsync(CreatePublisherDto dto)
        {
            var publisher = new Publisher
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Address = dto.Address,
                Website = dto.Website
            };

            await _repo.AddAsync(publisher);
            return MapToDto(publisher);
        }

        public async Task<bool> UpdateAsync(UpdatePublisherDto dto)
        {
            var publisher = await _repo.GetByIdAsync(dto.Id);
            if (publisher == null) return false;

            publisher.Name = dto.Name;
            publisher.Address = dto.Address;
            publisher.Website = dto.Website;

            await _repo.UpdateAsync(publisher);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var publisher = await _repo.GetByIdAsync(id);
            if (publisher == null) return false;

            _repo.Remove(publisher);
            return true;
        }

        private PublisherDto MapToDto(Publisher entity)
        {
            return new PublisherDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Address = entity.Address,
                Website = entity.Website,
                Books = entity.Books.Select(b => b.Title).ToList()
            };
        }
    }
}
