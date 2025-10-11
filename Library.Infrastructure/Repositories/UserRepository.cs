using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<LibraryUser> _userManager;

        public UserRepository(UserManager<LibraryUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IEnumerable<LibraryUser>> GetAllAsync() =>
            await _userManager.Users.ToListAsync();

        public async Task<LibraryUser?> GetByIdAsync(string id) =>
            await _userManager.FindByIdAsync(id);

        public async Task<LibraryUser?> GetByEmailAsync(string email) =>
            await _userManager.FindByEmailAsync(email);

        public async Task<IdentityResult> CreateAsync(LibraryUser user, string password) =>
            await _userManager.CreateAsync(user, password);

        public async Task<IdentityResult> UpdateAsync(LibraryUser user) =>
            await _userManager.UpdateAsync(user);

        public async Task<IdentityResult> DeleteAsync(LibraryUser user) =>
            await _userManager.DeleteAsync(user);

        public async Task<IList<string>> GetRolesAsync(LibraryUser user) =>
            await _userManager.GetRolesAsync(user);

        public async Task<IdentityResult> AddToRolesAsync(LibraryUser user, IEnumerable<string> roles) =>
            await _userManager.AddToRolesAsync(user, roles);

        public async Task<IdentityResult> RemoveFromRolesAsync(LibraryUser user, IEnumerable<string> roles) =>
            await _userManager.RemoveFromRolesAsync(user, roles);
    }
}

