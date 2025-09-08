using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Resources.Commands
{
    public  class UpdateResourcesCommand:IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int MicroserviceId { get; set; }
        public int? ScreenId { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required string ResourceType { get; set; }
        public string? ResourcePath { get; set; }
        public string? HttpMethod { get; set; }
        public string? Description { get; set; }
        public bool IsProtected { get; set; }
        public int? ParentResourceId { get; set; }
        public string? Metadata { get; set; } = "{}";

    }
}
