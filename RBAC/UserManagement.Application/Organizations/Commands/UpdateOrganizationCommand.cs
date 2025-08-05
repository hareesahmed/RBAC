using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Commands
{
    public class UpdateOrganizationCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Domain { get; set; }
        public string Status { get; set; } = "active";
        public string? SubscriptionPlan { get; set; }
        public int MaxUsers { get; set; } = 100;
        public string Settings { get; set; } = "{}";
        public DateTime CreatedAt { get; set; }

    }
}
