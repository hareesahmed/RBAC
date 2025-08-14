using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.Commands
{
    public class CreateMenuItemCommand : IRequest<ResponseEntity<Guid>>
    {
        public int MenuId { get; set; }
        public int? ScreenId { get; set; }
        public int? ParentItemId { get; set; }
        public required string Title { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; } = 0;
        public bool IsSeparator { get; set; }
        public string? ExternalUrl { get; set; }
        public string? BadgeText { get; set; }
        public string Metadata { get; set; } = "{}";
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
