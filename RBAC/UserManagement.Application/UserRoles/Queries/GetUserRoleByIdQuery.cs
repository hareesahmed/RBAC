using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.UserRoles.Queries
{
    public record GetUserRoleByIdQuery(Guid ExtId) : IRequest<ResponseEntity<UserRole>>;
}
