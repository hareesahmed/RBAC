using Core.Application.Customer.Queries;
using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Customer.QueryHandler
{
    public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, ResponseEntity<IEnumerable<Customers>>>
    {
        private readonly ICustomerRepository _repository;

        public GetAllCustomersHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<Customers>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var customers = await _repository.GetAllCustomersAsync();

                return new ResponseEntity<IEnumerable<Customers>>
                {
                    Result = customers,
                    StatusCode = 200,
                    Success = true,
                    Message = "Customers retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Customers>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving customers: {ex.Message}"
                };
            }
        }
    }
}
