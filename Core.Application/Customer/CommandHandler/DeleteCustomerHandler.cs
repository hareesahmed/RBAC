using Core.Application.Customer.Commands;
using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Customer.CommandHandler
{
    public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand, ResponseEntity<bool>>
    {
        private readonly ICustomerRepository _repository;

        public DeleteCustomerHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _repository.DeleteCustomerByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? 200 : 404,
                    Success = success,
                    Message = success ? "Customer deleted successfully." : "Customer not found or already deleted."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting customer: {ex.Message}"
                };
            }
        }
    }
}
