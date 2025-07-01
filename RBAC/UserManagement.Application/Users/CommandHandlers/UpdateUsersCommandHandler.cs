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
    public class UpdateUsersCommandHandler : IRequestHandler<UpdateUsersCommand>
    {
        private readonly IUsersRepository _userRepo;

        public UpdateUsersCommandHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<Unit> Handle(UpdateUsersCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                ExtId = request.ExtId,
                OrganizationId = request.OrganizationId,
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                AvatarUrl = request.AvatarUrl,
                UpdatedBy = request.UpdatedBy,
                Preferences = request.Preferences
            };

            await _userRepo.UpdateUsersAsync(user);
            return Unit.Value;
        }
    }

}
