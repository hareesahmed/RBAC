using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Roles.Queries;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Roles.QueryHandlers
{
    public class GetRoleByIdHandler : IRequestHandler<GetRoleByIdQuery,ResponseEntity<Role>>
    {
        private readonly IRoleRepository _repository;

        public GetRoleByIdHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Role>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetRoleByExtId(request.ExtId);

                return new ResponseEntity<Role>
                {
                    Result = result,
                    Success = result != null,
                    Message = result != null ? "Role found." : "Role not found.",
                    StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Role>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Failed to retrieve role. Error: {ex.Message}"
                };
            }
        }
    }
}
