using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Permissions.CommandHandlers
{
    public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, ResponseEntity<bool>>
    {
        private readonly IPermissionRepository _permissionRepository;
        public DeletePermissionCommandHandler(IPermissionRepository permissionRepository) => _permissionRepository = permissionRepository;

        public async Task<ResponseEntity<bool>> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var response = await _permissionRepository.DeletePermissionByExtIdAsync(request.ExtId);

            if (!response)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = $"Permission with ID '{request.ExtId}' not found."
                };
            }
            return new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Permission deleted successfully."
            };
        }
    }
}
