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
    public class PublisherRepository : GenericRepository<Publisher>, IPublisherRepository
    {
        private readonly LibraryDbContext _context;

        public PublisherRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Publisher?> GetByIdWithBooksAsync(Guid id)
        {
            return await _context.Publishers
                .Include(p => p.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Publisher>> GetAllWithBooksAsync()
        {
            return await _context.Publishers
                .Include(p => p.Books)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

