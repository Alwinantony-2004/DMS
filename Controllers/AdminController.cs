
using DMS.Models;
using DMS.ViewModels.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMS.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Admin Dashboard
        public async Task<IActionResult> Index(string? search)
        {
            var usersQuery = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                usersQuery = usersQuery.Where(u =>
                    u.FullName.Contains(search) ||
                    (u.Email != null && u.Email.Contains(search)));
            }

            var users = await usersQuery
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var totalUsers = await _userManager.Users.CountAsync();

            var activeUsers = await _userManager.Users
                .CountAsync(u => u.IsActive);

            var model = new UserListViewModel
            {
                Users = users,
                Search = search,
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                InactiveUsers = totalUsers - activeUsers
            };

            return View(model);
        }

        // Display Create User page
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        // Save New User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(
            CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check whether the selected role exists
            if (model.Role != "Admin" && model.Role != "User")
            {
                ModelState.AddModelError(
                    nameof(model.Role), "Invalid role selected.");

                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                ModelState.AddModelError(
                    nameof(model.Role), "Selected role does not exist.");

                return View(model);
            }

            // Check duplicate email
            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email), "This email is already registered.");

                return View(model);
            }

            // Create ApplicationUser object
            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Create user with hashed password
            var result = await _userManager.CreateAsync(
                user, model.Password);

            if (result.Succeeded)
            {
                // Assign selected role
                var roleResult = await _userManager.AddToRoleAsync(
                    user, model.Role);

                if (roleResult.Succeeded)
                {
                    TempData["Success"] =
                        "User created successfully!";

                    return RedirectToAction(nameof(Index));
                }

                // Roll back user creation if role assignment fails
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            // Display Identity validation errors
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // Display Edit User page
        public IActionResult EditUser(string id)
        {
            return View();
        }

        // Display User Details page
        public IActionResult UserDetails(string id)
        {
            return View();
        }
    }
}
