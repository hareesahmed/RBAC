using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Users.Commands;
using UserManagement.Domain.IRepository.Users;

namespace UserManagement.Application.Users.Handlers
{
    public class DeleteUsersCommandHandler : IRequestHandler<DeleteUserCommand>
    {
        private readonly IUsersRepository _userRepo;

        public DeleteUsersCommandHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                ExtId = request.ExtId

            };

            await _userRepo.DeleteUsersAsync(user.ExtId);
            return Unit.Value;
        }
    }

}
