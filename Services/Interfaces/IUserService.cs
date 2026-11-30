
using DMS.Models;

namespace DMS.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApplicationUser?> GetUserByIdAsync(string id);

        Task<List<ApplicationUser>> GetAllUsersAsync();

        Task<ApplicationUser?> CreateUserAsync(
            string fullName,
            string email,
            string password,
            string role);

        Task<bool> UpdateUserAsync(
            string id,
            string fullName,
            string email);

        Task<bool> AssignRoleAsync(
            string userId,
            string role);

        Task<bool> DeactivateUserAsync(string id);
    }
}
