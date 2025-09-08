using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Commands
{
    public class UpdateOrganizationCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public required string Name { get; set; } 
        public required string Code { get; set; } 
        public string? Domain { get; set; }
        public string Status { get; set; } = "active";
        public string? SubscriptionPlan { get; set; }
        public int MaxUsers { get; set; } = 100;
        public string Settings { get; set; } = "{}";
        public int UpdatedBy { get; set; }
    }
}
