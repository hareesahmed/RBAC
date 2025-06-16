using MediatR;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.BusinessTypes.Queries
{
    public record GetAllBusinessTypesQuery:IRequest<ResponseEntity<IEnumerable<BusinessType>>>;
}
