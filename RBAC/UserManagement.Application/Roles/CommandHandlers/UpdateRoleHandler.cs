using MediatR;
using UserManagement.Application.Roles.Commands;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Roles.CommandHandlers
{
    public class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand, Guid>
    {
        private readonly IRoleRepository _roleRepository;

        public UpdateRoleHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Guid> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            var updatedRole = new Role
            {
                ExtId = request.ExtId,
                OrganizationId = request.OrganizationId,
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,
                RoleType = request.RoleType,
                IsActive = request.IsActive,
                IsSystemRole = request.IsSystemRole,
                ParentRoleId = request.ParentRoleId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = request.CreatedBy // or updated_by, if preferred
            };

            await _roleRepository.UpdateRoleAsync(updatedRole);
            return updatedRole.ExtId;
        }
    }

}
