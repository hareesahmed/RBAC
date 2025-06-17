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
    public class GetAllScreenQueryHandler : IRequestHandler<GetAllScreenQuery, IEnumerable<Screen>>
    {
        private readonly IScreenRepository _repository;
        public GetAllScreenQueryHandler(IScreenRepository repository) => _repository = repository;

        public async Task<IEnumerable<Screen>> Handle(GetAllScreenQuery request, CancellationToken cancellationToken) =>
            await _repository.GetAllScreensAsync();
    }

}
