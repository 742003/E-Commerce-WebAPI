using EcommerceAPP.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Domain.Contracts
{
    public interface IunitOfWork
    {
        Task <int> SaveChangesAsync (CancellationToken ct  = default);

        IGenericRepository<TEntity,TKey> GetReository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>;

    }
}
