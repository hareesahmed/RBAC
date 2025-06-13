using MediatR;
using RBAC.Application.ScreenActions.Queries;
using RBAC.Application.Screens.Queries;
using RBAC.Domain.IRepository;
using RBAC.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBAC.Application.ScreenActions.QueryHandlers
{
    public class GetAllScreenActionQueryHandler :IRequestHandler<GetAllScreenActionQuery,IEnumerable<ScreenAction>>
    {
        private readonly IScreenActionRepository _repository;
        public GetAllScreenActionQueryHandler(IScreenActionRepository repository) => _repository = repository;
        public async Task<IEnumerable<ScreenAction>> Handle(GetAllScreenActionQuery request, CancellationToken cancellationToken) =>
            await _repository.GetAllScreenActionsAsync();
    }

}
