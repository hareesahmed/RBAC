using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Contact.Command
{
    public class DeleteContactCommand : IRequest<ResponseEntity<bool>>
    {
        [Required(ErrorMessage = "ExtId is required.")]
        public Guid ExtId { get; set; }
    }
}
