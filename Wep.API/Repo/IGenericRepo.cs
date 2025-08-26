using Microsoft.AspNetCore.JsonPatch;
using Wep.API.Data.Models;

namespace Wep.API.Repo
{
    public interface IGenericRepo<TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity?> GetByIdAsync(int id);
        Task AddAsync(TEntity entity);
        void Update(TEntity  entity);
     //   Task UpdateUsingPatch(JsonPatchDocument<TEntity>  jsonPatch, int id);
        void Delete(TEntity  entity);
        Task SaveAsync();
    }
}
