using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Microservices.Queries
{
    public class GetAllMicroservicesQuery : IRequest<ResponseEntity<List<Microservice>>>
    {
    }
}
