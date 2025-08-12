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
    public class GetCityByIdQueryHandler : IRequestHandler<GetCityByIdQuery, ResponseEntity<City>>
    {
        private readonly ICityRepository _repository;

        public GetCityByIdQueryHandler(ICityRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<City>> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<City>();

            try
            {
                var data = await _repository.GetCityByExtIdAsync(request.extId);

                if (data == null)
                    throw new Exception("City not found");

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "City retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving city: {ex.Message}";
            }

            return response;
        }
    }
}
