using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class UserRole : AuditableEntity
    {

        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }

        [Required]
        public DateTime AssignedAt { get; set; }

        public Guid? AssignedBy { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public string AssignmentContext { get; set; } = "{}";


        // public User? User { get; set; }
        // public Role? Role { get; set; }
    }
}
