using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;
using Library.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<LibraryUser>> GetAllAsync();
        Task<LibraryUser?> GetByIdAsync(string id);
        Task<LibraryUser?> GetByEmailAsync(string email);
        Task<IdentityResult> CreateAsync(LibraryUser user, string password);
        Task<IdentityResult> UpdateAsync(LibraryUser user);
        Task<IdentityResult> DeleteAsync(LibraryUser user);
        Task<IList<string>> GetRolesAsync(LibraryUser user);
        Task<IdentityResult> AddToRolesAsync(LibraryUser user, IEnumerable<string> roles);
        Task<IdentityResult> RemoveFromRolesAsync(LibraryUser user, IEnumerable<string> roles);
    }
}
