using Dapper;
using MediatR;
using Sales.Application.EnquiryTypes.Queries;
using Sales.Domain.IRepository.EnquiryTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.EnquiryTypes.QueryHandler
{
    public class GetEnquiryTypeByIdQueryHandler : IRequestHandler<GetEnquiryTypeByIdQuery, ResponseEntity<EnquiryType>>
    {
        private readonly IEnquiryTypeRepository _repository;

        public GetEnquiryTypeByIdQueryHandler(IEnquiryTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<EnquiryType>> Handle(GetEnquiryTypeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetByIdAsync(request.Id);

                if (data == null)
                {
                    return new ResponseEntity<EnquiryType>
                    {
                        StatusCode = 404,
                        Success = false,
                        Message = "Enquiry type not found"
                    };
                }

                return new ResponseEntity<EnquiryType>
                {
                    Result = data,
                    StatusCode = 200,
                    Success = true,
                    Message = "Enquiry type retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<EnquiryType>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving enquiry type: {ex.Message}"
                };
            }
        }
    }
}
