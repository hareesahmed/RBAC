using MediatR;
using Sales.Application.BusinessTypes.Queries;
using Sales.Domain.IRepository.BusinessTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.BusinessTypes.QueryHandler
{
    public class GetBusinessTypeByIdQueryHandler : IRequestHandler<GetBusinessTypeByIdQuery, ResponseEntity<BusinessType>>
    {
        private readonly IBusinessTypeRepository _repository;

        public GetBusinessTypeByIdQueryHandler(IBusinessTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<BusinessType>> Handle(GetBusinessTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<BusinessType>();

            try
            {
                var data = await _repository.GetByIdAsync(request.Id);

                if (data == null)
                    throw new Exception("Business type not found");

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Business type retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving business type: {ex.Message}";
            }
            return response;
        }
    }
}
