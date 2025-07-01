using MediatR;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.Queries
{
    public class GetNavigationMenuByIdQuery : IRequest<NavigationMenu>
    {
        public Guid ExtId { get; set; }

        public GetNavigationMenuByIdQuery(Guid ExtId) => this.ExtId = ExtId;
    }
}
