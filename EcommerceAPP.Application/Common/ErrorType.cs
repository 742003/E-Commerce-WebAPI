using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EcommerceAPP.Application.Common
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failer  = 0,
        Validation = 1, 
        NotFound= 2,    
        Conflict = 3,
        UnAuthorized = 4,
        Forbidden = 5,
        InvalidCreadentails = 6,
    }
}
