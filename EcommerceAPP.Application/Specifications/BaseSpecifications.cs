using EcommerceAPP.Domain.Common;
using EcommerceAPP.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Specifications
{
    public class BaseSpecifications<TEntity, TKey> : Ispecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Inculde
        public List<Expression<Func<TEntity, object>>> InculdeExpressions { get; private set; } = [];

        public void AddIncude(Expression<Func<TEntity, object>> expression)
        {
            InculdeExpressions.Add(expression);
        }

        #endregion

        #region Where
        public Expression<Func<TEntity, bool>> Criteria { get; private set; }
  
        public BaseSpecifications(Expression<Func<TEntity, bool>> criteria = null )
        {
            Criteria = criteria;
        }
        #endregion

        #region OrderBy

        public Expression<Func<TEntity, object>>? OrderBy { get; private set; }

        public void AddorderBy (Expression<Func<TEntity, object>>? orderBy )
            =>OrderBy = orderBy;


        public Expression<Func<TEntity, object>>? OrderByDesc { get; private set; }

        public void AddorderByDesc(Expression<Func<TEntity, object>>? orderByDesc)
           => OrderByDesc = orderByDesc;

        #endregion


        #region Pagination
        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; private set; }


        public void ApplyPagination(int PageSize,int PageIndex)
        {
            IsPaginated = true;
            Take = PageSize;
            Skip = (PageIndex - 1) * PageSize;   
        }

        #endregion

    }
}

