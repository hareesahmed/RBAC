using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Permissions.Commands
{
    public class UpdatePermissionCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        [Required(ErrorMessage = "Resource ID is required")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Permission name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Permission name must be between 2 and 100 characters")]
        public  string Name { get; set; }

        [Required(ErrorMessage = "Permission code is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Permission code must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Z0-9._]+$", ErrorMessage = "Permission code must contain only uppercase letters, numbers, dots, and underscores")]
        public  string Code { get; set; }

        [Required(ErrorMessage = "Action is required")]
        [StringLength(50, ErrorMessage = "Action cannot exceed 50 characters")]
        public  string Action { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        public bool IsSystemPermission { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
