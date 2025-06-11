using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class User
    {
        public Guid id { get; set; }
        public Guid organization_id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string password_hash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public bool is_verified { get; set; } = false;
        public DateTime? LastLoginAt { get; set; }
        public DateTime PasswordChangedAt { get; set; }
        public int failed_login_attempts { get; set; } = 0;
        public DateTime? LockedUntil { get; set; }
        public string Preferences { get; set; } = "{}";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        // Navigation properties
        //public Organization? Organization { get; set; }
        //public List<UserRole> UserRoles { get; set; } = new();
    }
}
