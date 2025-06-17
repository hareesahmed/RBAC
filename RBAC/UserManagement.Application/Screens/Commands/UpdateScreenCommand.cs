using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Screens.Commands
{
    public class UpdateScreenCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid MicroserviceId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string? Description { get; set; }
        public string ScreenType { get; set; } = "page";
        public string? RoutePath { get; set; }
        public Guid? ParentScreenId { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; } = 0;
        public bool IsMenuItem { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public string Metadata { get; set; } = "{}";
        public DateTime CreatedAt { get; set; }

    }

}
