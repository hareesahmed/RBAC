using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Screens.Commands
{
    public class DeleteScreenCommand : IRequest<bool>
    {
        public Guid ExtId { get; set; }
    }

}
