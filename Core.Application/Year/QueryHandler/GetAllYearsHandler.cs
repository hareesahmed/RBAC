using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Years.QueryHandler
{
    public class GetAllYearHandler : IRequestHandler<GetAllYearsQuery, ResponseEntity<IEnumerable<Year>>>
    {
        private readonly IYearRepository _repository;
        public GetAllYearHandler(IYearRepository repository) => _repository = repository;

        public async Task<ResponseEntity<IEnumerable<Year>>> Handle(GetAllYearsQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<IEnumerable<Year>>();
            try
            {
                var data = await _repository.GetAllYearAsync();
                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Year retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving Year: {ex.Message}";
            }
            return response;
        }
    }
}
