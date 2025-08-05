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
        private readonly IUserRoleRepository _repository;

        public GetUserRoleByIdHandler(IUserRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<UserRole>> Handle(GetUserRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var result=await _repository.GetUserRoleById(request.ExtId);
            if(result==null)
                throw new KeyNotFoundException("Roles not found Against this User");

            return new ResponseEntity<UserRole>
            {
                Result = result,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Fetched the Roles of the User"
            };
        }
    }
}
