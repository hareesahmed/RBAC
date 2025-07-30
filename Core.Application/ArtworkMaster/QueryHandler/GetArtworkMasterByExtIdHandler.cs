using Core.Application.ArtworkMaster.Queries;
using Core.Application.Cities.Queries;
using Core.Domain.IRepository.ArtworkMaster;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Domain.Models.ResponseEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkMaster.QueryHandler
{
    public class GetArtworkMasterByExtIdHandler : IRequestHandler<GetArtworkMasterByExtIdQuery, ResponseEntity<ArtworkMasterResponse>>
    {
        private readonly IArtworkMasterRepository _repository;
        public GetArtworkMasterByExtIdHandler(IArtworkMasterRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<ArtworkMasterResponse>> Handle(GetArtworkMasterByExtIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<ArtworkMasterResponse>();

            try
            {
                var master = await _repository.GetByIdExtAsync(request.ExtId);

                if (master == null)
                {
                    response.StatusCode = 404;
                    response.Success = false;
                    response.Message = "ArtworkMaster not found";
                    return response;
                }

                response.Result = new ArtworkMasterResponse
                {
                    Id = master.Id,
                    ExtId = master.ExtId,
                    Remarks = master.Remarks,
                    IsActive = master.IsActive,
                    ArtworkDetails = master.ArtworkDetails?.Select(d => new Domain.Models.ResponseEntity.ArtworkDetail
                    {
                        ExtId = d.ExtId,
                        ArtworkMasterId = d.ArtworkMasterId,
                        Remarks = d.Remarks
                    }).ToList()
                };

                response.StatusCode = 200;
                response.Success = true;
                response.Message = "ArtworkMaster retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving ArtworkMaster: {ex.Message}";
            }

            return response;
        }
    }
}

