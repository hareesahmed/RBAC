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
    public class GetAllSalesTypesQueryHandler : IRequestHandler<GetAllSalesTypesQuery, ResponseEntity<IEnumerable<SalesTypes>>>
    {
        private readonly ISalesTypeRepository _repository;

        public GetAllSalesTypesQueryHandler(ISalesTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<SalesTypes>>> Handle(GetAllSalesTypesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetAllAsync();
                return new ResponseEntity<IEnumerable<SalesTypes>>
                {
                    Result = data,
                    StatusCode = 200,
                    Success = true,
                    Message = "Sales types retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<SalesTypes>>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving sales types: {ex.Message}"
                };
            }
        }
    }
}
