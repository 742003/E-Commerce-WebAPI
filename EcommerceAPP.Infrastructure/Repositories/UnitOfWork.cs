using EcommerceAPP.Domain.Common;
using EcommerceAPP.Domain.Contracts;
using EcommerceAPP.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Infrastructure.Repositories
{
    public class UnitOfWork(StoreDbContext dbContext) : IunitOfWork
    {
        private readonly Dictionary<String, object> _Repos = [];
        public IGenericRepository<TEntity, TKey> GetReository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typename = typeof(TEntity).Name;

            if (_Repos.TryGetValue(typename, out object OldRepos))
                return (IGenericRepository<TEntity, TKey>)OldRepos;

            var NewRepo = new GenericRepository<TEntity,TKey>(dbContext);

            _Repos[typename] = NewRepo; 

            return NewRepo;

        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}
