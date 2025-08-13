using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Years.QueryHandler
{
    public class GetAllYearsQueryHandler : IRequestHandler<GetAllYearsQuery, ResponseEntity<IEnumerable<Year>>>
    {
        private readonly IYearRepository _yearRepository;
        public GetAllYearsQueryHandler(IYearRepository yearRepository) => _yearRepository = yearRepository;

        public async Task<ResponseEntity<IEnumerable<Year>>> Handle(GetAllYearsQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<IEnumerable<Year>>();
            try
            {
                var getAllYear = await _yearRepository.GetAllYearAsync();
                response.Result = getAllYear;
                response.StatusCode = StatusCodes.Status200OK;
                response.Success = true;
                response.Message = "Year retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Success = false;
                response.Message = $"Error retrieving Year: {ex.Message}";
            }
            return response;
        }
    }
}
