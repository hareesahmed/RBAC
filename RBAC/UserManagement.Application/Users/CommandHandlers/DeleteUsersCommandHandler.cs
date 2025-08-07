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
            try
            {
                var deletedUser = await _userRepo.DeleteUsersByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = deletedUser,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User deleted successfully"
                };
            }
            catch(Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting users: {ex.Message}"
                };
            }
        }
    }

}
