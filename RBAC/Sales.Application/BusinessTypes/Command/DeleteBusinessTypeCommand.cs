using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.BusinessTypes.Command
{
    public class DeleteBusinessTypeCommand : IRequest<ResponseEntity<bool>>
    {
        public int Id { get; set; }
    }
}
