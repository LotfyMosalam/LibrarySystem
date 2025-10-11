using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Library.Application.DTOs.Auth;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Library.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<LibraryUser> _userManager;
        private readonly RoleManager<LibraryRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IActivityLogger _activityLogger;

        public UserService(
            UserManager<LibraryUser> userManager,
            RoleManager<LibraryRole> roleManager,
            IConfiguration configuration,
            IActivityLogger activityLogger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _activityLogger = activityLogger;
        }

        public async Task<UserDto?> AuthenticateAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return null;

            var valid = await _userManager.CheckPasswordAsync(user, password);
            if (!valid)
                return null;

            var roles = await _userManager.GetRolesAsync(user);
            var token = GenerateJwtToken(user, roles);

            await _activityLogger.LogAsync(user.Id, "Authenticate", "User", $"User {user.Email} authenticated");

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Roles = roles,
                Token = token
            };
        }


        public async Task<UserDto?> CreateAsync(CreateUserDto dto)
        {
            var exists = await _userManager.FindByEmailAsync(dto.Email);
            if (exists != null)
                throw new Exception("Email already registered.");

            var user = new LibraryUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                FullName = dto.FullName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            if (dto.Roles != null)
            {
                foreach (var role in dto.Roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                        await _roleManager.CreateAsync(new LibraryRole { Name = role });

                    await _userManager.AddToRoleAsync(user, role);
                }
            }

            await _activityLogger.LogAsync(user.Id, "CreateUser", "User", $"User {user.Email} created");

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Roles = await _userManager.GetRolesAsync(user)
            };
        }

        
        public async Task<bool> AssignRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new LibraryRole { Name = roleName });

            var result = await _userManager.AddToRoleAsync(user, roleName);

            if (result.Succeeded)
                await _activityLogger.LogAsync(user.Id, "AssignRole", "User", $"Assigned role {roleName} to user {user.Email}");

            return result.Succeeded;
        }

        
        public async Task<bool> RemoveRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);

            if (result.Succeeded)
                await _activityLogger.LogAsync(user.Id, "RemoveRole", "User", $"Removed role {roleName} from user {user.Email}");

            return result.Succeeded;
        }

        
        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = _userManager.Users.ToList();
            var list = new List<UserDto>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                list.Add(new UserDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    FullName = u.FullName,
                    Roles = roles
                });
            }

            return list;
        }

        
        public async Task<UserDetailsDto?> GetByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDetailsDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Roles = roles.ToList(),
                IsActive = user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow
            };
        }

        
        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.Id);
            if (user == null)
                return false;

            user.Email = dto.Email;
            user.UserName = dto.UserName;
            user.PhoneNumber = dto.PhoneNumber;
            user.FullName = dto.UserName;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return false;

            var currentRoles = await _userManager.GetRolesAsync(user);
            var rolesToAdd = dto.Roles.Except(currentRoles).ToList();
            var rolesToRemove = currentRoles.Except(dto.Roles).ToList();

            if (rolesToAdd.Any())
                await _userManager.AddToRolesAsync(user, rolesToAdd);

            if (rolesToRemove.Any())
                await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

            user.LockoutEnd = dto.IsActive ? null : DateTimeOffset.MaxValue;
            await _userManager.UpdateAsync(user);

            await _activityLogger.LogAsync(user.Id, "UpdateUser", "User", $"User {user.Email} updated");

            return true;
        }

        
        public async Task<bool> DeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return false;

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
                await _activityLogger.LogAsync(user.Id, "DeleteUser", "User", $"User {user.Email} deleted");

            return result.Succeeded;
        }

        
        private string GenerateJwtToken(LibraryUser user, IEnumerable<string> roles)
        {
            var jwtSection = _configuration.GetSection("Jwt");
            var secret = jwtSection["Secret"] ?? throw new Exception("Jwt:Secret not configured");
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim("fullName", user.FullName ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
