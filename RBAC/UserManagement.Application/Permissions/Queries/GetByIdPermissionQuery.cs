using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Permissions.Queries
{
    public record GetByIdPermissionQuery : IRequest<Permission?>
    {
        public Guid ExtId { get; set; }
    }

}
