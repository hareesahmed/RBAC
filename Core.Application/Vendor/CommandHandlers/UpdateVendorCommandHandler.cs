using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Vendor.CommandHandlers
{
    public class UpdateVendorCommandHandler : IRequestHandler<UpdateVendorCommand, ResponseEntity<bool>>
    {
        private readonly IVendorRepository _repository;

        public UpdateVendorCommandHandler(IVendorRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updated = await _repository.UpdateVendorAsync(request.ExtId, request);

                return new ResponseEntity<bool>
                {
                    Result = updated,
                    StatusCode = updated ? 200 : 404,
                    Success = updated,
                    Message = updated ? "Vendor updated successfully" : "Vendor not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating vendor: {ex.Message}"
                };
            }
        }
    }
}
