using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.ScreenActions.Queries
{
    public class GetScreenActionByIdQuery : IRequest<ScreenAction>
    {
        public Guid ExtId { get; set; }
    }

}
