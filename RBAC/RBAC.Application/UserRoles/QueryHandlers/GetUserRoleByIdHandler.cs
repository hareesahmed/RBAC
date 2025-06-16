using MediatR;
using RBAC.Application.UserRoles.Queries;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Entity;

namespace RBAC.Application.UserRoles.QueryHandlers
{
    public class GetUserRoleByIdHandler : IRequestHandler<GetUserRoleByIdQuery, UserRole>
    {
        private readonly IUserRoleRepository _repository;

        public GetUserRoleByIdHandler(IUserRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<UserRole> Handle(GetUserRoleByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetUserRoleById(request.Id);
        }
    }
}
