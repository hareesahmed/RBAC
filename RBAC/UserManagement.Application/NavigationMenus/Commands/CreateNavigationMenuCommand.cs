using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class CreateNavigationMenuCommand : IRequest<ResponseEntity<Guid>>
    {
        public int? OrganizationId { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public  string Name { get; set; }
        [Required(ErrorMessage = "Code is required")]
        [StringLength(100, ErrorMessage = "Code cannot exceed 100 characters")]
        public  string Code { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [StringLength(50, ErrorMessage = "MenuType cannot exceed 50 characters")]
        public string? MenuType { get; set; } = "main";

        public bool IsActive { get; set; }
    }
}
