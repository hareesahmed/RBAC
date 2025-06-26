using MediatR;
using UserManagement.Application.UserRoles.Queries;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.UserRoles.QueryHandlers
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
            return await _repository.GetUserRoleById(request.ExtId);
        }
    }
}
