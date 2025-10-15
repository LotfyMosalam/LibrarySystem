using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Infrastructure.Repositories
{
    public class LanguageRepository : GenericRepository<Language>, ILanguageRepository
    {
        private readonly LibraryDbContext _context;

        public LanguageRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Language?> GetByNameAsync(string name)
        {
            return await _context.Languages
                .FirstOrDefaultAsync(l => l.Name.ToLower() == name.ToLower());
        }
    }
}