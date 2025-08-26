using Wep.API.Data.Models;

namespace Wep.API.Services.ServiceAbstract
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<Category> AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category , int id);
        Task DeleteCategoryAsync(int id);
       
    }
}
