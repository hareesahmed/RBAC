using MediatR;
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
        private readonly IPermissionRepository _repository;
        public DeletePermissionCommandHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<ResponseEntity<bool>> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var isDeleted = await _repository.DeletePermissionAsync(request.ExtId);

            if (!isDeleted)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 404,
                    Success = false,
                    Message = $"Permission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = 200,
                Success = true,
                Message = "Permission deleted successfully."
            };
        }
    }
}
