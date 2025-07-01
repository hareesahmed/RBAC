using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.Queries
{
    public class GetMenuItemByIdQuery : IRequest<ResponseEntity<MenuItem>>
    {
        public Guid ExtId { get; set; }

        public GetMenuItemByIdQuery(Guid ExtId)
        {
            this.ExtId = ExtId;
        }

    }
}
