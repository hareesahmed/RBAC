using Core.Application.ArtworkMaster.Command;
using Core.Application.Cities.Command;
using Core.Domain.IRepository.ArtworkMaster;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkMaster.CommandHandler
{
    public class DeleteArtworkMasterHandler : IRequestHandler<DeleteArtworkMasterCommand, ResponseEntity<bool>>
    {
        private readonly IArtworkMasterRepository _repository;

        public DeleteArtworkMasterHandler(IArtworkMasterRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteArtworkMasterCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "ArtworkMaster deleted successfully" : "ArtworkMaster not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting ArtworkMaster: {ex.Message}"
                };
            }
        }
    }
}
