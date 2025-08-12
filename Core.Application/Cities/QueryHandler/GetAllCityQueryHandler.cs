using Core.Application.Cities.Queries;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Cities.QueryHandler
{
    public class GetAllCitiesQueryHandler :IRequestHandler<GetAllCitiesQuery,
        ResponseEntity<IEnumerable<City>>>
    {
        private readonly ICityRepository _repository;
        public GetAllCitiesQueryHandler(ICityRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<City>>> Handle(GetAllCitiesQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<IEnumerable<City>>();

            try
            {
                var data = await _repository.GetAllCityAsync();
                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Cities retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving cities: {ex.Message}";
            }
            return response;
        }
    }
}
