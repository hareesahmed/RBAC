using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Roles.Queries
{
    public record GetAllRoleQuery : IRequest<IEnumerable<Role>> { }
}
