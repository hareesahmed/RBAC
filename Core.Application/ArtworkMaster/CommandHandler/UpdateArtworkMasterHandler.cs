using Core.Application.ArtworkMaster.Command;
using Core.Application.Cities.Command;
using Core.Domain.IRepository.ArtworkMaster;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkMaster.CommandHandler
{
    public class UpdateArtworkMasterHandler : IRequestHandler<UpdateArtworkMasterCommand, ResponseEntity<bool>>
    {
        private readonly IArtworkMasterRepository _repository;

        public UpdateArtworkMasterHandler(IArtworkMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateArtworkMasterCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new ArtworkMasters
                {
                    ExtId = request.ExtId,
                    Remarks = request.Remarks,
                    UpdatedAt = DateTime.Now,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = request.IsActive
                };
                var result = await _repository.UpdateAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "ArtworkMaster updated successfully" : "ArtworkMaster not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating ArtworkMaster: {ex.Message}"
                };
            }
        }
    }
}
