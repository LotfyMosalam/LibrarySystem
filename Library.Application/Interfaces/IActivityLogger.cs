using Library.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Interfaces
{
    public interface IActivityLogger
    {
        Task LogAsync(string userId, string action, string entity, string metadata);
        Task<IEnumerable<ActivityLogDto>> GetByUserIdAsync(string userId);
    }
}
