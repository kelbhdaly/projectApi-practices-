
using Azure;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Wep.API.Data.DbContexts;
using Wep.API.Data.Models;

namespace Wep.API.Repo
{
    public class GenericRepo<TEntity>(AppDbContext _context) : IGenericRepo<TEntity> where TEntity : class
    {
        public async Task AddAsync(TEntity  entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
        }

        public  void Delete(TEntity entity)
        {
            
            _context.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _context.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public  void Update(TEntity entity )
        {
            _context.Set<TEntity>().Update(entity);
        }

        //public async Task UpdateUsingPatch(JsonPatchDocument<TEntity> jsonPatch, int id)
        //{
        //    var findCategory = await _context.Categories.SingleOrDefaultAsync(c => c.Id == id);
        //    if (findCategory == null)
        //    {
        //        throw new ArgumentException("Category not found");
        //    }
        //    category.ApplyTo(findCategory);
        //    _context.Categories.Update(findCategory);

        //}

       
    }
}
