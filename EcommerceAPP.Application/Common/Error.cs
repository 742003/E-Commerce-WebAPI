using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Common
{
    public record Error ( string code, string Description ,ErrorType Type = ErrorType.Failer  )
    {
        public static Error Failer(String code = "General.Failure", string Description = "General Failure Desc")
            => new Error (code,Description,ErrorType.Failer);

           public static Error Validation(String code = "General.Validation", string Description = "General Validation Desc")
            => new Error (code,Description,ErrorType.Validation);

        public static Error NotFound(String code = "General.NotFound", string Description = "General NotFound Desc")
           => new Error(code, Description, ErrorType.NotFound);

        public static Error Conflict(String code = "General.Conflict", string Description = "General Conflict Desc")
           => new Error(code, Description, ErrorType.Conflict);

        public static Error UnAuthorized(String code = "General.UnAuthorized", string Description = "General UnAuthorized Desc")
           => new Error(code, Description, ErrorType.UnAuthorized);

        public static Error Forbidden(String code = "General.Forbidden", string Description = "General Forbidden Desc")
           => new Error(code, Description, ErrorType.Forbidden);

        public static Error InvalidCreadentails(String code = "General.InvalidCreadentails", string Description = "General InvalidCreadentails Desc")
           => new Error(code, Description, ErrorType.InvalidCreadentails);
    }

}
