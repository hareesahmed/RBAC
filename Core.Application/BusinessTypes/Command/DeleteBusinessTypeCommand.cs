using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Models.Common;

namespace Core.Application.BusinessTypes.Command
{
    public class DeleteBusinessTypeCommand : IRequest<ResponseEntity<bool>>
    {
        public int Id { get; set; }
    }
}
