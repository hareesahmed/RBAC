using MediatR;
using Core.Application.BusinessTypes.Queries;
using Core.Domain.IRepository.BusinessTypes;
using Core.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Models.Common;

namespace Core.Application.BusinessTypes.QueryHandler
{
    public class GetAllBusinessTypesQueryHandler : IRequestHandler<GetAllBusinessTypesQuery, ResponseEntity<IEnumerable<BusinessType>>>
    {
        private readonly IBusinessTypeRepository _repository;

        public GetAllBusinessTypesQueryHandler(IBusinessTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<BusinessType>>> Handle(GetAllBusinessTypesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetAllAsync();

                return new ResponseEntity<IEnumerable<BusinessType>>
                {
                    Result = data,
                    StatusCode = 200,
                    Success = true,
                    Message = "Business types retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<BusinessType>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving business types: {ex.Message}"
                };
            }
        }
    }
}
