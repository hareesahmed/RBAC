using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Years.QueryHandler
{
    public class GetYearsByExtIdQueryHandler : IRequestHandler<GetYearByExtIdQuery, ResponseEntity<Year>>
    {
        private readonly IYearRepository _yearRepository;
        public GetYearsByExtIdQueryHandler(IYearRepository yearRepository) => _yearRepository = yearRepository;

        public async Task<ResponseEntity<Year>> Handle(GetYearByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _yearRepository.GetYearByExtIdAsync(request.ExtId);
            if (result == null)
            {
                return new ResponseEntity<Year>
                {
                    Success = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Year not found"
                };
            }
            return new ResponseEntity<Year>
            {
                Result = result,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Year retrieved successfully!"
            };
        }
    }
}
