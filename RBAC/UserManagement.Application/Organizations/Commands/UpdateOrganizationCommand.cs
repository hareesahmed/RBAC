using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Commands
{
    public class UpdateOrganizationCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }

        [Required(ErrorMessage = "Organization name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Organization name must be between 2 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Organization code is required")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Organization code must be between 2 and 20 characters")]
        [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Organization code must contain only uppercase letters, numbers, and underscores")]
        public string Code { get; set; }

        [StringLength(150, ErrorMessage = "Domain cannot exceed 150 characters")]
        public string? Domain { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [StringLength(50, ErrorMessage = "Subscription plan cannot exceed 50 characters")]
        public string? SubscriptionPlan { get; set; }

        [Range(1, 10000, ErrorMessage = "Max users must be between 1 and 10000")]
        public int MaxUsers { get; set; } = 100;
        public string? Settings { get; set; } = "{}";
        public int UpdatedBy { get; set; }
    }
}
