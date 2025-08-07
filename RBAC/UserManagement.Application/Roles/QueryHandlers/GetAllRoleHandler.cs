using MediatR;
using UserManagement.Application.Roles.Queries;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.QueryHandlers
{
    public class GetAllRoleHandler : IRequestHandler<GetAllRoleQuery,ResponseEntity<IEnumerable<Role>>>
    {
        private readonly IRoleRepository _repository;

        public GetAllRoleHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<Role>>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var roles = await _repository.GetAllRole();
                return new ResponseEntity<IEnumerable<Role>>
                {
                    Result = roles,
                    Success = true,
                    StatusCode = 200,
                    Message = "Roles retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Role>>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Failed to retrieve roles. Error: {ex.Message}"
                };
            }
        }
    }
}
