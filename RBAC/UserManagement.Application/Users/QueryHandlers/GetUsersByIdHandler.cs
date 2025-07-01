using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Users.Queries;
using MediatR;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.QueryHandlers
{
    public class GetUsersByIdHandler : IRequestHandler<GetUsersByIdQuery, User>
    {
        private readonly IUsersRepository _userRepo;

        public GetUsersByIdHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<User> Handle(GetUsersByIdQuery request, CancellationToken cancellationToken)
        {
            return await _userRepo.GetByIdUsersAsync(request.ExtId);
        }
    }

}
