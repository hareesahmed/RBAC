using MediatR;
using RBAC.Application.Screens.Queries;
using RBAC.Domain.IRepository;
using RBAC.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace RBAC.Application.Screens.QueryHandlers
{
    public class GetScreenByIdQueryHandler : IRequestHandler<GetScreenByIdQuery, Screen>
    {
        private readonly IScreenRepository _repository;
        public GetScreenByIdQueryHandler(IScreenRepository repository) => _repository = repository;

        public async Task<Screen?> Handle(GetScreenByIdQuery request, CancellationToken cancellationToken) =>
            await _repository.GetByIdScreensAsync(request.Id);

        
    }

}
