using Core.Application.Cities.Command;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Cities.CommandHandler
{
    public class DeleteCityCommandHandler : IRequestHandler<DeleteCityCommand, ResponseEntity<bool>>
    {
        private readonly ICityRepository _repository;

        public DeleteCityCommandHandler(ICityRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteCityCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteCityByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "City deleted successfully" : "City not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting City: {ex.Message}"
                };
            }
        }
    }
}
