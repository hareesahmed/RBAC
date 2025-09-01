using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.UserRoles.Queries;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.UserRoles.QueryHandlers
{
    public class GetUserRoleByExtIdHandler : IRequestHandler<GetUserRoleByExtIdQuery, ResponseEntity<UserRole>>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        public GetUserRoleByExtIdHandler(IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public async Task<ResponseEntity<UserRole>> Handle(GetUserRoleByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _userRoleRepository.GetUserRoleByExtId(request.extId);

            return new ResponseEntity<UserRole>
            {
                Result = result,
                Success = result != null,
                StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                Message = result != null
                    ? $"Fetched the Role of the User with ExtId: {request.extId}"
                    : $"Roles of the User with ExtId: {request.extId} do not exist"
            };
        }
    }
}
