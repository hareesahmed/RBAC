using Core.Application.ArtworkDetail.Command;
using Core.Domain.IRepository.ArtworkDetail;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkDetail.CommandHandler
{
    public class UpdateArtworkDetailHandler : IRequestHandler<UpdateArtworkDetailCommand, ResponseEntity<bool>>
    {
        private readonly IArtworkDetailRepository _repository;

        public UpdateArtworkDetailHandler(IArtworkDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateArtworkDetailCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new ArtworkDetails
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
                    Message = result ? "ArtworkDetail updated successfully" : "ArtworkDetail not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating ArtworkDetail: {ex.Message}"
                };
            }
        }
    }
}
