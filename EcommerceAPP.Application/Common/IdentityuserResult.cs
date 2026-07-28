using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Common
{
    public class IdentityuserResult
    {
        public IdentityuserResult(string id , string email , string username ,string displayname)
        {
            Id = id;
            Email = email;
            UserName=username;
            DisplayName=displayname;    

        }

        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string DisplayName { get; set; } = default!;

    }
}
