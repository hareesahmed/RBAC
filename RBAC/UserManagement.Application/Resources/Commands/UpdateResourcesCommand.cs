using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Resources.Commands
{
    public  class UpdateResourcesCommand:IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        [Required(ErrorMessage = "Microservice ID is required")]
        public int MicroserviceId { get; set; }
        public int ScreenId { get; set; }

        [Required(ErrorMessage = "Resource name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Resource name must be between 2 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Resource code is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Resource code must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Z0-9._]+$", ErrorMessage = "Resource code must contain only uppercase letters, numbers, dots, and underscores")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Resource type is required")]
        [StringLength(50, ErrorMessage = "Resource type cannot exceed 50 characters")]
        public string ResourceType { get; set; }

        [StringLength(500, ErrorMessage = "Resource path cannot exceed 500 characters")]
        public string? ResourcePath { get; set; }

        [StringLength(10, ErrorMessage = "HTTP method cannot exceed 10 characters")]
        public string? HttpMethod { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsProtected { get; set; }

        public int? ParentResourceId { get; set; }
        public string? Metadata { get; set; } = "{}";
    }
}
