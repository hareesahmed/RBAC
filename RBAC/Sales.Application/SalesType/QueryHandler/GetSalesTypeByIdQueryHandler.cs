using MediatR;
using Sales.Application.SalesType.Queries;
using Sales.Domain.IRepository.SalesType;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.SalesType.QueryHandler
{
    public class GetSalesTypeByIdQueryHandler : IRequestHandler<GetSalesTypeByIdQuery, ResponseEntity<SalesTypes>>
    {
        private readonly ISalesTypeRepository _repository;

        public GetSalesTypeByIdQueryHandler(ISalesTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<SalesTypes>> Handle(GetSalesTypeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetByIdAsync(request.Id);

                return data is null
                    ? new ResponseEntity<SalesTypes>
                    {
                        StatusCode = 404,
                        Success = false,
                        Message = "Sales type not found"
                    }
                    : new ResponseEntity<SalesTypes>
                    {
                        Result = data,
                        StatusCode = 200,
                        Success = true,
                        Message = "Sales type fetched successfully"
                    };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<SalesTypes>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
