using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Users.Commands;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Users.Handlers
{
    public class DeleteUsersCommandHandler : IRequestHandler<DeleteUserCommand, ResponseEntity<bool>>
    {
        private readonly IUsersRepository _userRepo;
        public DeleteUsersCommandHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var deletedUser = await _userRepo.DeleteUsersByExtIdAsync(request.ExtId);

            return new ResponseEntity<bool>
            {
                Result = deletedUser,
                Success = deletedUser,
                StatusCode = deletedUser
                    ? StatusCodes.Status200OK
                    : StatusCodes.Status404NotFound,
                Message = deletedUser
                    ? "User deleted successfully"
                    : $"User with ExtId {request.ExtId} not found"
            };
        }
    }

}
