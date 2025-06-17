using MediatR;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.ScreenActions.QueryHandlers
{
    public class GetAllScreenActionQueryHandler :IRequestHandler<GetAllScreenActionQuery,IEnumerable<ScreenAction>>
    {
        private readonly IScreenActionRepository _repository;
        public GetAllScreenActionQueryHandler(IScreenActionRepository repository) => _repository = repository;
        public async Task<IEnumerable<ScreenAction>> Handle(GetAllScreenActionQuery request, CancellationToken cancellationToken) =>
            await _repository.GetAllScreenActionsAsync();
    }

}
