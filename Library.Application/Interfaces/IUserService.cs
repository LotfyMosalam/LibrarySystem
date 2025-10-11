using Library.Application.DTOs.Auth;

namespace Library.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> AuthenticateAsync(string email, string password);

        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDetailsDto?> GetByIdAsync(string id);
        Task<UserDto?> CreateAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(UpdateUserDto dto);
        Task<bool> DeleteAsync(string id);

        Task<bool> AssignRoleAsync(string userId, string roleName);
        Task<bool> RemoveRoleAsync(string userId, string roleName);
    }
}
