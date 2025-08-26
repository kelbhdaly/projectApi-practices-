using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Wep.API.Data.DbContexts;
using Wep.API.Repo;

namespace Wep.API.UnitOfWork
{
    public class UniteOfWork(AppDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];

        public IGenericRepo<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            //Get Type Name
            var TypeName = typeof(TEntity).Name;

           
            if (_repositories.ContainsKey(TypeName))
                return (IGenericRepo<TEntity>)_repositories[TypeName];
            else
            {
              
                var Repository = new GenericRepo<TEntity>(_dbContext);

               
                _repositories["TypeName"] = Repository;
                return Repository;
            }
        }

        public async Task SaveAsync()
        {
          await  _dbContext.SaveChangesAsync();
        }
        

    }
}
