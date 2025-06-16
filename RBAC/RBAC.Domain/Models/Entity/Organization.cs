using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Organization
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Organization name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Organization name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Organization code is required")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Organization code must be between 2 and 20 characters")]
        [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Organization code must contain only uppercase letters, numbers, and underscores")]
        public string Code { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Domain cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid domain format")]
        public string? Domain { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^(active|inactive|suspended)$", ErrorMessage = "Status must be active, inactive, or suspended")]
        public string Status { get; set; } = "active";

        [StringLength(50, ErrorMessage = "Subscription plan cannot exceed 50 characters")]
        public string? SubscriptionPlan { get; set; }

        [Range(1, 10000, ErrorMessage = "Max users must be between 1 and 10000")]
        public int MaxUsers { get; set; } = 100;

        [Required]
        public string Settings { get; set; } = "{}";

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime DeletedAt { get; set; }
    }
}
