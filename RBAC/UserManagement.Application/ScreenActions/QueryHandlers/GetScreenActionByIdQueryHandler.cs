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
    public class GetScreenActionByIdQueryHandler : IRequestHandler<GetScreenActionByIdQuery, ResponseEntity<ScreenAction>>
    {
        private readonly IScreenActionRepository _repository;

        public GetScreenActionByIdQueryHandler(IScreenActionRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<ScreenAction>> Handle(GetScreenActionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetScreenActionsByExtIdAsync(request.ExtId);

                return new ResponseEntity<ScreenAction>
                {
                    Result = result,
                    Success = result != null,
                    Message = result != null ? "Screen action found." : "Screen action not found.",
                    StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<ScreenAction>
                {
                    Result = null,
                    Success = false,
                    Message = $"Error retrieving screen action: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
