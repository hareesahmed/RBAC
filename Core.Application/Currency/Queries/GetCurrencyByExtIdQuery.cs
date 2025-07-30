using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Currencies.Queries
{
    public record GetCurrencyByExtIdQuery(Guid ExtId) : IRequest<ResponseEntity<Currency>>;
}
