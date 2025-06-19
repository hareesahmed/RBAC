using MediatR;
using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Models.Common;

namespace Core.Application.BusinessTypes.Queries
{
    public record GetAllBusinessTypesQuery:IRequest<ResponseEntity<IEnumerable<BusinessType>>>;
}
