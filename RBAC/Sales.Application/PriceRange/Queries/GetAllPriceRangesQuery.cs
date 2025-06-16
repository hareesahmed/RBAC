using MediatR;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.PriceRange.Queries
{
    public record GetAllPriceRangesQuery: IRequest<ResponseEntity<IEnumerable<PriceRanges>>>;
}
