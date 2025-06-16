using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class RolePermission
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Role ID is required")]
        public Guid RoleId { get; set; }

        [Required(ErrorMessage = "Permission ID is required")]
        public Guid PermissionId { get; set; }

        [Required]
        public DateTime GrantedAt { get; set; }

        public Guid? GrantedBy { get; set; }

        // Navigation properties
        public Role? Role { get; set; }
        public Permission? Permission { get; set; }
    }
}
