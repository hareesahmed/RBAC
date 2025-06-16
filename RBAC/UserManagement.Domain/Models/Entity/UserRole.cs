using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class UserRole
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Role ID is required")]
        public Guid RoleId { get; set; }

        [Required]
        public DateTime AssignedAt { get; set; }

        public Guid? AssignedBy { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public string AssignmentContext { get; set; } = "{}";

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        // public User? User { get; set; }
        // public Role? Role { get; set; }
    }
}
