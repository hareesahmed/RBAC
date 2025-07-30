using Core.Application.ArtworkDetail.Queries;
using Core.Domain.IRepository.ArtworkDetail;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkDetail.QueryHandler
{
    public class GetArtworkDetailByExtIdHandler : IRequestHandler<GetArtworkDetailByExtIdQuery, ResponseEntity<ArtworkDetails>>
    {
        private readonly IArtworkDetailRepository _repository;
        public GetArtworkDetailByExtIdHandler(IArtworkDetailRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<ArtworkDetails>> Handle(GetArtworkDetailByExtIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<ArtworkDetails>();
            try
            {
                var data = await _repository.GetByExtIdAsync(request.ExtId);

                if (data == null)
                {
                    response.StatusCode = 404;
                    response.Success = false;
                    response.Message = "ArtworkDetails not found";
                    return response;
                }

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "ArtworkDetails retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving ArtworkDetails: {ex.Message}";
            }
            return response;
        }
    }
}
