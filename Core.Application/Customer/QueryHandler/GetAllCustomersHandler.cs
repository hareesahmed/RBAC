using Core.Application.Customer.Queries;
using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Customer.QueryHandler
{
    public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, ResponseEntity<IEnumerable<Customers>>>
    {
        private readonly ICustomerRepository _customerRepository;
        public GetAllCustomersHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<ResponseEntity<IEnumerable<Customers>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var customers = await _customerRepository.GetAllCustomersAsync();
                return new ResponseEntity<IEnumerable<Customers>>
                {
                    Result = customers,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Customers retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Customers>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving customers: {ex.Message}"
                };
            }
        }
    }
}
