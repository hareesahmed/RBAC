using MediatR;
using UserManagement.Application.Screens.Commands;
using UserManagement.Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Screens.CommandHandlers
{
    public class DeleteScreenCommandHandler : IRequestHandler<DeleteScreenCommand, bool>
    {
        private readonly IScreenRepository _repository;
        public DeleteScreenCommandHandler(IScreenRepository repository) => _repository = repository;

        public async Task<bool> Handle(DeleteScreenCommand request, CancellationToken cancellationToken) =>
            await _repository.DeleteScreensAsync(request.ExtId);
    }

}
