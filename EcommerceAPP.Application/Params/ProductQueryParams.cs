using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Params
{
    public class ProductQueryParams
    {
        public int? brandId { get; set; }    

        public int? typeId { get; set; }    

        public string? searchValue { get; set; }    

        public ProductSortingOptions sort {  get; set; }   


        public int pageIndex { get; set; }  = 1;

        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;


        private int _pageSize = DefaultPageSize; 

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize:(value < 1 ? DefaultPageSize : value);
        }


    }
}
