using Core.Application.Vendor.Queries;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Vendor.QueryHandlers
{
    public class GetVendorByExtIdQueryHandler:IRequestHandler<GetVendorByExtIdQuery, ResponseEntity<Vendors>>
    {
        private readonly IVendorRepository _vendorRepository;
        public GetVendorByExtIdQueryHandler(IVendorRepository vendorRepository) 
        { 
            _vendorRepository = vendorRepository;
        }
        public async Task<ResponseEntity<Vendors>> Handle(GetVendorByExtIdQuery request,CancellationToken cancellationToken)
        {
            try
            {
                var getVendors = await _vendorRepository.GetVendorByExtIdAsync(request.ExtId);
                if (getVendors == null)
                {
                    return new ResponseEntity<Vendors>
                    {
                        Result = null,
                        StatusCode = StatusCodes.Status404NotFound,
                        Success = false,
                        Message = "Vendors not found."
                    };
                }
                return new ResponseEntity<Vendors>
                {
                    Result = getVendors,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Vendors retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Vendors>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving Vendors: {ex.Message}"
                };
            }

        }
    }
}
