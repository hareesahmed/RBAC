using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Years.Queries
{
    public record GetYearByExtIdQuery(Guid ExtId) : IRequest<ResponseEntity<Year>>;
}
