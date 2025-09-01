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
    public class GetRoleByExtIdHandler : IRequestHandler<GetRoleByExtIdQuery,ResponseEntity<Role>>
    {
        private readonly IRoleRepository _roleRepository;

        public GetRoleByExtIdHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ResponseEntity<Role>> Handle(GetRoleByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _roleRepository.GetRoleByExtId(request.ExtId);

            return new ResponseEntity<Role>
            {
                Result = result,
                Success = result != null,
                Message = result != null ? "Role found." : "Role not found.",
                StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
            };
        }
    }
}
