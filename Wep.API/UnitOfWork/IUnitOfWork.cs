using Wep.API.Repo;

namespace Wep.API.UnitOfWork
{
    public interface IUnitOfWork
    {
        IGenericRepo<TEntity> GetRepository<TEntity>() where TEntity : class ;
        Task SaveAsync();
    }
}
