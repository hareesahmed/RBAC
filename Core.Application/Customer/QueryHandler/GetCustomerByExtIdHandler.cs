using Core.Application.Customer.Queries;
using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Customer.QueryHandler
{
    public class GetCustomerByExtIdHandler : IRequestHandler<GetCustomerByExtIdQuery, ResponseEntity<Customers>>
    {
        private readonly ICustomerRepository _customerRepository;
        public GetCustomerByExtIdHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<ResponseEntity<Customers>> Handle(GetCustomerByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _customerRepository.GetCustomerByExtIdAsync(request.ExtId);
                return new ResponseEntity<Customers>
                {
                    Result = customer,
                    StatusCode = customer != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = customer != null,
                    Message = customer != null ? "Customer found." : "Customer not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Customers>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error fetching customer: {ex.Message}"
                };
            }
        }
    }
}
