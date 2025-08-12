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
    public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, ResponseEntity<Customers>>
    {
        private readonly ICustomerRepository _repository;

        public GetCustomerByIdHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Customers>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _repository.GetCustomerByExtIdAsync(request.ExtId);

                return new ResponseEntity<Customers>
                {
                    Result = customer,
                    StatusCode = customer != null ? 200 : 404,
                    Success = customer != null,
                    Message = customer != null ? "Customer found." : "Customer not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Customers>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error fetching customer: {ex.Message}"
                };
            }
        }
    }
}
