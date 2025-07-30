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
    public class DeleteVendorCommandHandler : IRequestHandler<DeleteVendorCommand, ResponseEntity<bool>>
    {
        private readonly IVendorRepository _repository;

        public DeleteVendorCommandHandler(IVendorRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteVendorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteVendorAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Vendor deleted successfully." : "Vendor not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting vendor: {ex.Message}"
                };
            }
        }
    }
}
