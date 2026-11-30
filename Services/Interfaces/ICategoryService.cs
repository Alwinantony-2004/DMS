
using DMS.Models;

namespace DMS.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetUserCategoriesAsync(string userId);

        Task<Category?> GetCategoryByIdAsync(int id, string userId);

        Task<bool> CreateCategoryAsync(Category category);

        Task<bool> UpdateCategoryAsync(Category category);

        Task<bool> DeleteCategoryAsync(int id, string userId);
    }
}
