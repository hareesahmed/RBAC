using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Vendor.CommandHandlers
{
    public class CreateVendorCommandHandler : IRequestHandler<CreateVendorCommand, ResponseEntity<Guid>>
    {
        private readonly IVendorRepository _vendorRepository;
        public CreateVendorCommandHandler(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }
        public async Task<ResponseEntity<Guid>> Handle(CreateVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var createVendor = await _vendorRepository.CreateVendorAsync(request);

                return new ResponseEntity<Guid>
                {
                    Result = createVendor,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Vendor created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating vendor: {ex.Message}"
                };
            }
        }
    }

}
