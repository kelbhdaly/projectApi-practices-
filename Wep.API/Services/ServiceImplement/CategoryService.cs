using Wep.API.Data.Models;
using Wep.API.Services.ServiceAbstract;
using Wep.API.UnitOfWork;

namespace Wep.API.Services.ServiceImplement
{
    public class CategoryService(IUnitOfWork _uniteOfWork) : ICategoryService
    {
        public async Task<Category> AddCategoryAsync(Category category)
        {
            var categoryRepo = _uniteOfWork.GetRepository<Category>();
            try
            {
                if (categoryRepo != null)
                    await categoryRepo.AddAsync(category);
                await _uniteOfWork.SaveAsync();
                return category;
            }
            catch (Exception ex)
            {

                throw new Exception($"Category Not Be Add {ex.Message}");
            }

        }

        public async Task DeleteCategoryAsync(int id)
        {
            var categoryRepo = _uniteOfWork.GetRepository<Category>();
            var category = await categoryRepo.GetByIdAsync(id);
            if (category is null)
                throw new ArgumentException($"Category With Id {id} Not Found");
            else
            {
                categoryRepo.Delete(category);
                await _uniteOfWork.SaveAsync();
            }
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            var categoryRepo = _uniteOfWork.GetRepository<Category>();
            return await categoryRepo.GetAllAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            var categoryRepo = _uniteOfWork.GetRepository<Category>();
            var category = await categoryRepo.GetByIdAsync(id);
            if (category is null)
                throw new Exception($"Category With Id {id} Not Found");
            return category;
        }

        public async Task UpdateCategoryAsync(Category category, int id)
        {
            var categoryRepo = _uniteOfWork.GetRepository<Category>();
            try
            {
                var oldCategory = await categoryRepo.GetByIdAsync(id);
                if (oldCategory is null)
                    throw new Exception($"Category With Id {id} Not Found");
                else
                {
                    oldCategory.Name = category.Name;
                    oldCategory.Notes = category.Notes;             
                    categoryRepo.Update(oldCategory);
                    await _uniteOfWork.SaveAsync();
                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }
    }
}
