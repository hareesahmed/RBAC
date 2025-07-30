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
    public class CreateArtworkMasterHandler : IRequestHandler<CreateArtworkMasterCommand, ResponseEntity<Guid>>
    {
        private readonly IArtworkMasterRepository _repository;

        public CreateArtworkMasterHandler(IArtworkMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateArtworkMasterCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new ArtworkMasters
                {
                    ExtId = Guid.NewGuid(),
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
