using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.Commands
{
    public class UpdateMicroserviceCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? BaseUrl { get; set; }
        public string? Version { get; set; }
        public bool IsActive { get; set; } = true;
        public string? HealthCheckEndpoint { get; set; }
        public string? DocumentationUrl { get; set; }
    }
}
