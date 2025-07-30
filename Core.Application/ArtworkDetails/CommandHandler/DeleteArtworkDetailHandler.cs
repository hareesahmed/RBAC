using Core.Application.ArtworkDetail.Command;
using Core.Application.Cities.Command;
using Core.Domain.IRepository.ArtworkDetail;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkDetail.CommandHandler
{
    public class DeleteArtworkDetailHandler : IRequestHandler<DeleteArtworkDetailCommand, ResponseEntity<bool>>
    {
        private readonly IArtworkDetailRepository _repository;

        public DeleteArtworkDetailHandler(IArtworkDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteArtworkDetailCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "ArtworkDetail deleted successfully" : "ArtworkDetail not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting ArtworkDetail: {ex.Message}"
                };
            }
        }
    }
}
