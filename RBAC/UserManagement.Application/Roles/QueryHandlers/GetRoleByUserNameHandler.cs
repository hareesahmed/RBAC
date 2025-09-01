using MediatR;
using UserManagement.Application.Roles.Queries;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.QueryHandlers
{
    public class GetRoleByUserNameHandler : IRequestHandler<GetRoleByUserNameQuery, ResponseEntity<List<String>>>
    {
        private readonly IRoleRepository _roleRepository;

        public GetRoleByUserNameHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ResponseEntity<List<String>>> Handle(GetRoleByUserNameQuery request, CancellationToken cancellationToken)
        {
            return await _roleRepository.GetRoleByUserName(request.userName);
        }
    }
}
