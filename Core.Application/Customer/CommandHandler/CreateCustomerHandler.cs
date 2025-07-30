using Core.Application.Customer.Commands;
using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Customer.CommandHandler
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, ResponseEntity<int>>
    {
        private readonly ICustomerRepository _repository;

        public CreateCustomerCommandHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var customer = new Customers
                {
                    ExtId = Guid.NewGuid(),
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
                    IsDeleted=false,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    CreatedBy = request.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var id = await _repository.CreateCustomerAsync(customer);

                return new ResponseEntity<int>
                {
                    Result = id,
                    StatusCode = id > 0 ? 201 : 400,
                    Success = id > 0,
                    Message = id > 0 ? "Customer created successfully." : "Failed to create customer."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating customer: {ex.Message}"
                };
            }
        }
    }

}
