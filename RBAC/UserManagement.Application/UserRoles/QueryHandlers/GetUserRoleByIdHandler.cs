using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.UserRoles.Queries;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.UserRoles.QueryHandlers
{
    public class GetUserRoleByIdHandler : IRequestHandler<GetUserRoleByIdQuery, ResponseEntity<UserRole>>
    {
        private readonly IUserRoleRepository _userRoleRepository;

        public GetUserRoleByIdHandler(IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public async Task<ResponseEntity<UserRole>> Handle(GetUserRoleByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _userRoleRepository.GetUserRoleByExtId(request.extId);

                return new ResponseEntity<UserRole>
                {
                    Result = result,
                    Success = result != null,
                    StatusCode = StatusCodes.Status200OK,
                    Message = result!=null? $"Fetched the Role of the User with ExtId: {request.extId}": $"Roles of the User with ExtId: {request.extId} not exist"
                };
            }
            catch(Exception ex)
            {
                return new ResponseEntity<UserRole>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error fetching user roles: {ex.Message}"
                };
            }
          
        }
    }
}
