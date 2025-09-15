using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.MenuItems.Commands
{
    public class CreateMenuItemCommand : IRequest<ResponseEntity<Guid>>
    {
        [Required(ErrorMessage = "MenuId is required.")]
        public int MenuId { get; set; }
        public int? ScreenId { get; set; }
        public int? ParentItemId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public  string Title { get; set; }

        [StringLength(100, ErrorMessage = "Icon cannot exceed 100 characters.")]
        public string? Icon { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "SortOrder must be greater than or equal to 0.")]
        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; }

        public bool IsSeparator { get; set; }

        [Url(ErrorMessage = "ExternalUrl must be a valid URL (http, https, or ftp).")]
        [StringLength(500, ErrorMessage = "ExternalUrl cannot exceed 500 characters.")]
        public string? ExternalUrl { get; set; }

        [StringLength(20, ErrorMessage = "BadgeText cannot exceed 20 characters.")]
        public string? BadgeText { get; set; }

        public string? Metadata { get; set; } = "{}";
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
