using Core.Application.Vendor.Queries;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Vendor.QueryHandlers
{
    public class GetAllVendorQueryHandler : IRequestHandler<GetAllVendorQuery, ResponseEntity<IEnumerable<Vendors>>>
    {
        private readonly IVendorRepository _vendorRepository;
        public GetAllVendorQueryHandler(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }

        public async Task<ResponseEntity<IEnumerable<Vendors>>> Handle(GetAllVendorQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var vendors = await _vendorRepository.GetAllVendorsAsync();

                return new ResponseEntity<IEnumerable<Vendors>>
                {
                    Result = vendors,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Vendors retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Vendors>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving vendors: {ex.Message}"
                };
            }
        }
    }
}
