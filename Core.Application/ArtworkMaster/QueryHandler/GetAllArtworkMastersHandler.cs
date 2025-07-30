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
    public class GetAllArtworkMastersHandler : IRequestHandler<GetAllArtworkMastersQuery,
        ResponseEntity<IEnumerable<ArtworkMasterResponse>>>
    {
        private readonly IArtworkMasterRepository _repository;
        public GetAllArtworkMastersHandler(IArtworkMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<ArtworkMasterResponse>>> Handle(GetAllArtworkMastersQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<IEnumerable<ArtworkMasterResponse>>();

            try
            {
                var masters = await _repository.GetAllAsync();

                var result = masters.Select(master => new ArtworkMasterResponse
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
                }).ToList();

                response.Result = result;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "ArtworkMasters retrieved successfully";
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving ArtworkMasters: {ex.Message}";
            }

            return response;
        }
    }
}
