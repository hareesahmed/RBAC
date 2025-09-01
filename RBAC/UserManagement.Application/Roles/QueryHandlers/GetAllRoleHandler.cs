using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Roles.Queries;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Roles.QueryHandlers
{
    public class GetAllRoleHandler : IRequestHandler<GetAllRoleQuery,ResponseEntity<IEnumerable<Role>>>
    {
        private readonly IRoleRepository _roleRepository;

        public GetAllRoleHandler(IRoleRepository repository)
        {
            _roleRepository = repository;
        }
        public async Task<ResponseEntity<IEnumerable<Role>>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
        {
            var roles = await _roleRepository.GetAllRole();

            return new ResponseEntity<IEnumerable<Role>>
            {
                Result = roles,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Roles retrieved successfully."
            };
        }
    }
}
