using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class NavigationMenu : AuditableEntity
    {
        
        public int OrganizationId { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Code is required")]
        [StringLength(100, ErrorMessage = "Code cannot exceed 100 characters")]
        public required string Code { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "MenuType is required")]
        [StringLength(50, ErrorMessage = "MenuType cannot exceed 50 characters")]
        public string? MenuType { get; set; } = "main";

        public bool IsActive { get; set; } = true;
    }
}

