using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Domain.Entities.Orders
{
    public enum OrderStatus
    {
        Pending = 0,    

        PaymentRecvied = 1, 

        PaymendFailed = 2,  
    }
}
