using EcommerceAPP.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Domain.Contracts
{
    public interface Ispecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        List<Expression<Func<TEntity , object>>> InculdeExpressions { get; }   
        
        Expression<Func<TEntity , bool>> Criteria { get; }

       Expression<Func<TEntity, object>> OrderBy { get; }
       Expression<Func<TEntity, object>> OrderByDesc { get; }

        int Take { get; }   

        int Skip { get; }   

        bool IsPaginated { get; }   


    }

}
