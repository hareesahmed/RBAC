using MediatR;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.UserRoles.CommandHandlers
{
    public class CreateUserRoleHandler : IRequestHandler<CreateUserRoleCommand, Guid>
    {
        private readonly IUserRoleRepository _repository;

        public CreateUserRoleHandler(IUserRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateUserRoleCommand request, CancellationToken cancellationToken)
        {
            var userRole = new UserRole
            {
                ExtId = Guid.NewGuid(),
                UserId = request.UserId,
                RoleId = request.RoleId,
                IsActive = request.IsActive,
                ExpiresAt = DateTime.UtcNow,
                AssignedAt = DateTime.UtcNow,
                AssignedBy = request.AssignedBy,
                AssignmentContext = request.AssignmentContext,
                IsDeleted = false,
                DeletedAt = DateTime.UtcNow,
            };

            await _repository.InsertUserRoleAsync(userRole);
            return userRole.ExtId;
        }
    }

}
