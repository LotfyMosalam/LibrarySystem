using Library.Application.DTOs;
using Library.Application.DTOs.Languages;
using Library.Application.Interfaces;
using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly ILanguageRepository _repository;

        public LanguageService(ILanguageRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LanguageDto>> GetAllAsync()
        {
            var languages = await _repository.GetAllAsync();
            return languages.Select(l => new LanguageDto
            {
                Id = l.Id,
                Name = l.Name,
                IsoCode = l.IsoCode
            });
        }

        public async Task<LanguageDto?> GetByIdAsync(Guid id)
        {
            var language = await _repository.GetByIdAsync(id);
            if (language == null) return null;

            return new LanguageDto
            {
                Id = language.Id,
                Name = language.Name,
                IsoCode = language.IsoCode
            };
        }

        public async Task<Guid> CreateAsync(CreateLanguageDto dto)
        {
            var language = new Language
            {
                Name = dto.Name,
                IsoCode = dto.IsoCode
            };

            await _repository.AddAsync(language);
            return language.Id;
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateLanguageDto dto)
        {
            var language = await _repository.GetByIdAsync(id);
            if (language == null) return false;

            language.Name = dto.Name;
            language.IsoCode = dto.IsoCode;
            language.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(language);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var language = await _repository.GetByIdAsync(id);
            if (language == null) return false;

            await _repository.DeleteAsync(language);
            return true;
        }
    }
}
