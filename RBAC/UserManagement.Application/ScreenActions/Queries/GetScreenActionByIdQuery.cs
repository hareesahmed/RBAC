using MediatR;
using RBAC.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBAC.Application.ScreenActions.Queries
{
    public class GetScreenActionByIdQuery : IRequest<ScreenAction>
    {
        public Guid Id { get; set; }
    }

}
