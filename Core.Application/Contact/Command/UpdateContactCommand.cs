using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Contact.Command
{
    public class UpdateContactCommand : IRequest<ResponseEntity<bool>>
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public string ContactName { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public long? CrNumber { get; set; }
        public string Type { get; set; }
        public string Email { get; set; }
        public int ScreenId { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
