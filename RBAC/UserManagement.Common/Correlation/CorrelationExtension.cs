using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Common.Co_relation
{
    public static class CorrelationExtension
    {
            public static IApplicationBuilder UseCorrelationMiddleware(this IApplicationBuilder builder)
            {
                return builder.UseMiddleware<CorrelationMiddleware>();
            }
     }
}
