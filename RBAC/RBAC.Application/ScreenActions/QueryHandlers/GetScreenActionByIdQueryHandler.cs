using MediatR;
using RBAC.Application.ScreenActions.Queries;
using RBAC.Domain.IRepository;
using RBAC.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBAC.Application.ScreenActions.QueryHandlers
{
    public class GetScreenActionByIdQueryHandler : IRequestHandler<GetScreenActionByIdQuery, ScreenAction>
    {
        private readonly IScreenActionRepository _repository;
        public GetScreenActionByIdQueryHandler(IScreenActionRepository repository) => _repository = repository;

        public async Task<ScreenAction?> Handle(GetScreenActionByIdQuery request, CancellationToken cancellationToken) =>
            await _repository.GetByIdScreenActionsAsync(request.Id);

        
    }

}
