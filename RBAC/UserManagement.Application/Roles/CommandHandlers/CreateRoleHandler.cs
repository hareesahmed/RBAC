using MediatR;
using UserManagement.Application.Roles.Commands;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.CommandHandlers
{
    public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, ResponseEntity<Guid>>
    {
        private readonly IRoleRepository _roleRepository;
        public CreateRoleHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var roleEntity = new Role
                {
                    ExtId = Guid.NewGuid(),
                    OrganizationId = request.OrganizationId,
                    Name = request.Name,
                    Code = request.Code,
                    Description = request.Description,
                    RoleType = request.RoleType,
                    IsActive = request.IsActive,
                    IsSystemRole = request.IsSystemRole,
                    ParentRoleId = request.ParentRoleId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.CreatedBy,
                    IsDeleted = false,
                    DeletedAt = DateTime.UtcNow,
                };
                var roleId = await _roleRepository.CreateRoleAsync(roleEntity);
                return new ResponseEntity<Guid>
                {
                    Result = roleId,
                    Success = true,
                    StatusCode = 201,
                    Message = "Role created successfully."
                };

            }
            catch(Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Failed to create role. Error: {ex.Message}"
                };
            }
        }
    }
}
