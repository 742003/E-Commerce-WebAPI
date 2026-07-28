using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Contracts
{
   public interface ITokenServices
    {
        string CreateToken ( string userId , string email ,string username ,IEnumerable<string> roles );    
    }
}
