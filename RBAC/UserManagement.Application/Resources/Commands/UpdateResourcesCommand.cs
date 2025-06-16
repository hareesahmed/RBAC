using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Resources.Commands
{
    public  class UpdateResourcesCommand:IRequest<bool>
    {
        public Guid Id { get; set; }
        public Guid MicroserviceId { get; set; }
        public Guid ScreenId { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? ResourceType { get; set; }
        public string? ResourcePath { get; set; }
        public string? HttpMethod { get; set; }
        public string? Description { get; set; }
        public bool IsProtected { get; set; }
        public Guid? ParentResourceId { get; set; }
        public string? Metadata { get; set; } = "{}";
        public DateTime CreatedAt {  get; set; }

    }
}
