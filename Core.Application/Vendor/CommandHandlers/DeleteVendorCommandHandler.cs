using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Vendor.CommandHandlers
{
    public class DeleteVendorCommandHandler : IRequestHandler<DeleteVendorCommand, ResponseEntity<bool>>
    {
        private readonly IVendorRepository _vendorRepository;

        public DeleteVendorCommandHandler(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var deleteVendor = await _vendorRepository.DeleteVendorByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = deleteVendor,
                    StatusCode = deleteVendor ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = deleteVendor,
                    Message = deleteVendor ? "Vendor deleted successfully." : "Vendor not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting vendor: {ex.Message}"
                };
            }
        }
    }
}
