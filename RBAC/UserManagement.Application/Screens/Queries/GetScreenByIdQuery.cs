using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.Queries
{
    public class GetScreenByIdQuery : IRequest<Screen>
    {
        public Guid ExtId { get; set; }
    }

}
