using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.ScreenActions.QueryHandlers
{
    public class GetScreenActionByExtIdQueryHandler : IRequestHandler<GetScreenActionByExtIdQuery, ResponseEntity<ScreenAction>>
    {
        private readonly IScreenActionRepository _screenActionRepository;

        public GetScreenActionByExtIdQueryHandler(IScreenActionRepository repository)
        {
            _screenActionRepository = repository;
        }

        public async Task<ResponseEntity<ScreenAction>> Handle(GetScreenActionByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _screenActionRepository.GetScreenActionsByExtIdAsync(request.ExtId);

            return new ResponseEntity<ScreenAction>
            {
                Result = result,
                Success = result != null,
                Message = result != null ? "Screen action found." : "Screen action not found.",
                StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
            };
        }
    }
}
