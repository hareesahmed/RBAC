using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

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
                var result = await _vendorRepository.PatchVendorAsync(request.ExtId, request.Vendor);


                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = true,
                    StatusCode = 200,
                    Message = "Vendor patched successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = 500,
                    Message = $"Error patching vendor: {ex.Message}"
                };
            }
        }
    }

}
