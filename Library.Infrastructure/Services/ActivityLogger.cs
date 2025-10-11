using Library.Application.DTOs.Auth;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Services
{
    public class ActivityLogger : IActivityLogger
    {
        private readonly LibraryDbContext _context;

        public ActivityLogger(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActivityLogDto>> GetByUserIdAsync(string userId)
        {
            var logs = await _context.ActivityLogs
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.PerformedAt)
                .ToListAsync();

            return logs.Select(l => new ActivityLogDto
            {
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                PerformedAt = l.PerformedAt,
                Metadata = l.Metadata,
                IpAddress = l.IpAddress
            });
        }

        public async Task LogAsync(string userId, string action, string entity, string metadata)
        {
            var log = new ActivityLog
            {
                UserId = userId,
                Action = action,
                PerformedAt = DateTime.UtcNow,
                EntityType = entity,
                EntityId = null,
                Metadata = metadata
            };

            await _context.ActivityLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}
