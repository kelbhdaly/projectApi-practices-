using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Wep.API.Data.Models;
using Wep.API.Repo;
using Wep.API.Services.ServiceAbstract;
using Wep.API.Services.ServiceImplement;

namespace Wep.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(ICategoryService _categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }   
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategoryById(int id)
        {
          var category= await  _categoryService.GetCategoryByIdAsync(id);
            return Ok(category);
            
        }
        [HttpPost]
        public async Task<IActionResult> AddCategory(Category category)
        {
            var addCategory = await _categoryService.AddCategoryAsync(category);
            return Ok(category);
        }
        [HttpPut]
        public async Task<ActionResult> UpdateCategory(Category category)
        {
            await  _categoryService.UpdateCategoryAsync(category, category.Id);
            return Ok(category);
        } 
        
        //[HttpPatch]
        //public async Task<ActionResult> UpdateCategoryUsingPatch([FromBody]JsonPatchDocument<Category> category
        //    ,[FromRoute]int id)
        //{
        //    await _categoryRepo.UpdateUsingPatch(category ,id);
        //    await _categoryRepo.SaveAsync();
        //    return Ok(category);
        //}
        [HttpDelete("{categoryId}")]
        public async Task<ActionResult> DeleteCategory(int categoryId)
        {
            await _categoryService.DeleteCategoryAsync(categoryId);
            return Ok();
        }
    }
}