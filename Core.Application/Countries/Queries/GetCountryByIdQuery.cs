using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Countries.Queries
{
    public record GetCountryByIdQuery(Guid extId) : IRequest<ResponseEntity<Country>>;
}
