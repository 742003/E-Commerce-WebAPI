using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Common
{
    public class PaginationResult<TEntity>
    {
        public PaginationResult(IReadOnlyList<TEntity> data ,int PageIndex, int PageSize, int Count)
        {
            this.data = data;
            this.PageIndex = PageIndex;
            this.PageSize = PageSize;
            this.Count = Count; 
                         
        }
        public IReadOnlyList<TEntity> data { get; set; } = [];  


        public int  PageIndex { get; set; } 

        public int PageSize { get; set; }   

        public int Count { get; set; }  


    }


    
}
