using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Models.Common;

namespace Core.Application.BusinessTypes.Command
{
    public class UpdateBusinessTypeCommand : IRequest<ResponseEntity<bool>>
    {
        public int BusinessTypeId { get; set; }
        public string BusinessTypeName { get; set; }
        public bool IsActive { get; set; }
        public int LoginId { get; set; }
        public string HostName { get; set; }
        public string UpdatedBy { get; set; }
    }
}
