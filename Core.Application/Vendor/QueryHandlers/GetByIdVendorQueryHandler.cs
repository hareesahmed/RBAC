using Core.Application.Vendor.Queries;
using Core.Domain.IRepository.Vendor;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Domain.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Vendor.QueryHandlers
{
    public class GetByIdVendorQueryHandler:IRequestHandler<GetByIdVendorQuery, ResponseEntity<Vendors>>
    {
        private readonly IVendorRepository _vendorRepository;
        public GetByIdVendorQueryHandler(IVendorRepository vendorRepository) 
        { 
            _vendorRepository = vendorRepository;
        }
        public async Task<ResponseEntity<Vendors>> Handle(GetByIdVendorQuery handler,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _vendorRepository.GetVendorByIdAsync(handler.ExtId);

                if (result == null)
                {
                    return new ResponseEntity<Vendors>
                    {
                        Result = null,
                        StatusCode = 404,
                        Success = false,
                        Message = "Vendors not found."
                    };
                }

                return new ResponseEntity<Vendors>
                {
                    Result = result,
                    StatusCode = 200,
                    Success = true,
                    Message = "Vendors retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Vendors>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving Vendors: {ex.Message}"
                };
            }

        }
    }
}
