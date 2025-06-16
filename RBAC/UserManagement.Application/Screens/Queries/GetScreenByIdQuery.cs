using MediatR;
using RBAC.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace RBAC.Application.Screens.Queries
{
    public class GetScreenByIdQuery : IRequest<Screen>
    {
        public Guid Id { get; set; }
    }

}
