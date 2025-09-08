using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Screens.Commands
{
    public class UpdateScreenCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int MicroserviceId { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required string DisplayName { get; set; }
        public string? Description { get; set; }
        public string ScreenType { get; set; } = "page";
        public string? RoutePath { get; set; }
        public int? ParentScreenId { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; } = 0;
        public bool IsMenuItem { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public string Metadata { get; set; } = "{}";
        public int? UpdatedBy { get; set; }
    }

}
