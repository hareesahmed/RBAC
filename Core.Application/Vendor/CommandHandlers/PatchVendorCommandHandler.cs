using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Vendor.CommandHandlers
{
    public class PatchVendorCommandHandler : IRequestHandler<PatchVendorCommand, ResponseEntity<bool>>
    {
        private readonly IVendorRepository _vendorRepository;
        public PatchVendorCommandHandler(IVendorRepository vendorRepository)
        {
          _vendorRepository = vendorRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(PatchVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _vendorRepository.PatchVendorByExtIdAsync(request.ExtId, request.Vendor);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Vendor patched successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error patching vendor: {ex.Message}"
                };
            }
        }
    }

}
