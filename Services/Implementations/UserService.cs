
using DMS.Models;
using DMS.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DMS.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            return await _userManager.Users.ToListAsync();
        }

        public async Task<ApplicationUser?> CreateUserAsync(
            string fullName,
            string email,
            string password,
            string role)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
                return null;

            var user = new ApplicationUser
            {
                FullName = fullName,
                Email = email,
                UserName = email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                return null;

            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _userManager.DeleteAsync(user);
                return null;
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return null;
            }

            return user;
        }

        public async Task<bool> UpdateUserAsync(
            string id,
            string fullName,
            string email)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return false;

            var existingEmail = await _userManager.FindByEmailAsync(email);

            if (existingEmail != null && existingEmail.Id != id)
                return false;

            user.FullName = fullName;

            var emailResult = await _userManager.SetEmailAsync(user, email);

            if (!emailResult.Succeeded)
                return false;

            var usernameResult = await _userManager.SetUserNameAsync(user, email);

            return usernameResult.Succeeded;
        }

        public async Task<bool> AssignRoleAsync(
            string userId,
            string role)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null ||
                !await _roleManager.RoleExistsAsync(role))
                return false;

            var existingRoles = await _userManager.GetRolesAsync(user);

            if (existingRoles.Contains(role))
                return true;

            if (existingRoles.Any())
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(user, existingRoles);

                if (!removeResult.Succeeded)
                    return false;
            }

            var result = await _userManager.AddToRoleAsync(user, role);

            return result.Succeeded;
        }

        public async Task<bool> DeactivateUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return false;

            user.IsActive = false;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }
    }
}
