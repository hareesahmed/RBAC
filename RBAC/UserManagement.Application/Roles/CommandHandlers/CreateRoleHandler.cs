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
    public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, Guid>
    {
        private readonly IRoleRepository _repository;

        public CreateRoleHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var role = new Role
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

            await _repository.InsertRoleAsync(role);
            return role.ExtId;
        }
    }
}
