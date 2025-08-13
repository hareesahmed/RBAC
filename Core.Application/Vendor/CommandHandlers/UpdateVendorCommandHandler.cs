using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Vendor.CommandHandlers
{
    public class UpdateVendorCommandHandler : IRequestHandler<UpdateVendorCommand, ResponseEntity<bool>>
    {
        private readonly IVendorRepository _vendorRepository;

        public UpdateVendorCommandHandler(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updateVendor = await _vendorRepository.UpdateVendorByExtIdAsync(request.ExtId, request.Vendor);

                return new ResponseEntity<bool>
                {
                    Result = updateVendor,
                    StatusCode = updateVendor ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = updateVendor,
                    Message = updateVendor ? "Vendor updated successfully" : "Vendor not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating vendor: {ex.Message}"
                };
            }
        }
    }
}
