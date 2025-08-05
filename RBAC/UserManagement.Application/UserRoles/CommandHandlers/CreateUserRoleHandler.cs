using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.UserRoles.CommandHandlers
{
    public class CreateUserRoleHandler : IRequestHandler<CreateUserRoleCommand, ResponseEntity<Guid>>
    {
        private readonly IUserRoleRepository _repository;

        public CreateUserRoleHandler(IUserRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateUserRoleCommand request, CancellationToken cancellationToken)
        {
            var userRole = new UserRole
            {
                ExtId = Guid.NewGuid(),
                UserId = request.UserId,
                RoleId = request.RoleId,
                ExpiresAt = DateTime.UtcNow,
                AssignedAt = DateTime.UtcNow,
                AssignedBy = request.AssignedBy,
                AssignmentContext = request.AssignmentContext,
                IsDeleted = false,
                DeletedAt = DateTime.UtcNow,
            };

            await _repository.InsertUserRoleAsync(userRole);
                       
            return new ResponseEntity<Guid>
            {
                Result = userRole.ExtId,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "User Created successfully"
            };
        }
    }

}
