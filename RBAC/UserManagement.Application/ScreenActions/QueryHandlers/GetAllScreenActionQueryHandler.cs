using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.ScreenActions.QueryHandlers
{
    public class GetAllScreenActionQueryHandler : IRequestHandler<GetAllScreenActionQuery, ResponseEntity<IEnumerable<ScreenAction>>>
    {
        private readonly IScreenActionRepository _screenActionRepository;

        public GetAllScreenActionQueryHandler(IScreenActionRepository repository)
        {
            _screenActionRepository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<ScreenAction>>> Handle(GetAllScreenActionQuery request, CancellationToken cancellationToken)
        {
            var result = await _screenActionRepository.GetAllScreenActionsAsync();

            return new ResponseEntity<IEnumerable<ScreenAction>>
            {
                Result = result,
                Success = true,
                Message = "Screen actions retrieved successfully.",
                StatusCode = StatusCodes.Status200OK
            };
        }
    }
}
