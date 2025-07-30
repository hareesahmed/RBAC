using Core.Application.ShipmentMode.Commands;
using Core.Application.Vendor.Commands;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Core.Application.Vendor.CommandHandlers
{
    public class CreateVendorCommandHandler : IRequestHandler<CreateVendorCommand, ResponseEntity<Guid>>
    {
        private readonly IVendorRepository _repository;

        public CreateVendorCommandHandler(IVendorRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var vendorId = await _repository.CreateVendorAsync(request);

                return new ResponseEntity<Guid>
                {
                    Result = vendorId,
                    StatusCode = 201,
                    Success = true,
                    Message = "Vendor created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating vendor: {ex.Message}"
                };
            }
        }
    }

}
