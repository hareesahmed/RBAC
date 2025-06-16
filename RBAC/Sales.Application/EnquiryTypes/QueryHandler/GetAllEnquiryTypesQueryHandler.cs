using MediatR;
using Sales.Application.EnquiryTypes.Queries;
using Sales.Domain.IRepository.EnquiryTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.EnquiryTypes.QueryHandler
{
    public class GetAllEnquiryTypesQueryHandler : IRequestHandler<GetAllEnquiryTypesQuery, ResponseEntity<IEnumerable<EnquiryType>>>
    {
        private readonly IEnquiryTypeRepository _repository;

        public GetAllEnquiryTypesQueryHandler(IEnquiryTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<EnquiryType>>> Handle(GetAllEnquiryTypesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetAllAsync();

                return new ResponseEntity<IEnumerable<EnquiryType>>
                {
                    Result = data,
                    StatusCode = 200,
                    Success = true,
                    Message = "Enquiry types retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<EnquiryType>>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving enquiry types: {ex.Message}"
                };
            }
        }
    }
}
