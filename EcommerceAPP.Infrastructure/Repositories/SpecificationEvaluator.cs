using EcommerceAPP.Domain.Common;
using EcommerceAPP.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Infrastructure.Repositories
{
    public class SpecificationEvaluator
    {

        public  static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity> InputQuery
            ,Ispecifications<TEntity,TKey> specifications) where TEntity : BaseEntity<TKey>

        {
            var query = InputQuery;

            if(specifications.InculdeExpressions.Count > 0) 
            {
                 query = specifications.InculdeExpressions.Aggregate(query, (current, expression) => current.Include(expression));

            }

            if (specifications.Criteria is not null)
            { 
                
                query = query.Where(specifications.Criteria);   
            }

            if (specifications.OrderBy is not null)
            {
                query = query.OrderBy(specifications.OrderBy);
            }

            if ( specifications.OrderByDesc is not null)
            {
                query  = query.OrderByDescending(specifications.OrderByDesc);   
            }

            if (specifications.IsPaginated)
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);  
            }

            return query;

        }
    }
}
