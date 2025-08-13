using Core.Application.Customer.Commands;
using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Customer.CommandHandler
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, ResponseEntity<bool>>
    {
        private readonly ICustomerRepository _customerRepository;
        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Customers
                {
                    ExtId = request.ExtId,
                    CustomerCode = request.CustomerCode,
                    CreditControlStatus = request.CreditControlStatus,
                    ApprovalStatus = request.ApprovalStatus,
                    CreditLimit = request.CreditLimit,
                    CprNumber = request.CprNumber,
                    SijjilatScreenshotUrl = request.SijjilatScreenshotUrl,
                    DefaultAddress = request.DefaultAddress,
                    ShippingAddress = request.ShippingAddress,
                    BillingAddress = request.BillingAddress,
                    CityId = request.CityId,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };
                var success = await _customerRepository.UpdateCustomerByExtIdAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest,
                    Success = success,
                    Message = success ? "Customer updated successfully." : "Failed to update customer."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating customer: {ex.Message}"
                };
            }
        }
    }
}
