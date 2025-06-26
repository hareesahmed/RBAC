using MediatR;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.QueryHandlers
{
    public class GetScreenByIdQueryHandler : IRequestHandler<GetScreenByIdQuery, Screen>
    {
        private readonly IScreenRepository _repository;
        public GetScreenByIdQueryHandler(IScreenRepository repository) => _repository = repository;

        public async Task<Screen?> Handle(GetScreenByIdQuery request, CancellationToken cancellationToken) =>
            await _repository.GetByIdScreensAsync(request.ExtId);

        
    }

}
