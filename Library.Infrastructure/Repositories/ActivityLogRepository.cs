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
    public class ActivityLogRepository : GenericRepository<ActivityLog>, IActivityLogRepository
    {
        private readonly LibraryDbContext _context;
        public ActivityLogRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActivityLog>> GetLogsByUserIdAsync(string userId)
        {
            return await _context.ActivityLogs
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.PerformedAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

