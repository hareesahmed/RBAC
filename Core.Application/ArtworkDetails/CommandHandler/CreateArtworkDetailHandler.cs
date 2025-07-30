using Core.Application.ArtworkDetail.Command;
using Core.Application.Cities.Command;
using Core.Domain.IRepository.ArtworkDetail;
using Core.Domain.IRepository.Cities;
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
    public class CreateArtworkDetailHandler : IRequestHandler<CreateArtworkDetailCommand, ResponseEntity<Guid>>
    {
        private readonly IArtworkDetailRepository _repository;

        public CreateArtworkDetailHandler(IArtworkDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateArtworkDetailCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new ArtworkDetails
                {
                    ExtId = Guid.NewGuid(),
                    ArtworkMasterId= request.ArtworkMasterId,
                    Remarks=request.Remarks,
                    CreatedBy = request.CreatedBy,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = true,
                    IsDeleted = false 
                };

                var id = await _repository.CreateAsync(entity);

                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Artwork Master created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating Artwork Master: {ex.Message}"
                };
            }
        }
    }
}
