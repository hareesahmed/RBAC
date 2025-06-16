using MediatR;
using Sales.Application.EnquiryTypes.Command;
using Sales.Domain.IRepository.EnquiryTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.EnquiryTypes.CommandHandler
{
    public class DeleteEnquiryTypeCommandHandler : IRequestHandler<DeleteEnquiryTypeCommand, ResponseEntity<bool>>
    {
        private readonly IEnquiryTypeRepository _repository;

        public DeleteEnquiryTypeCommandHandler(IEnquiryTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteEnquiryTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _repository.DeleteAsync(request.Id);

                return new ResponseEntity<bool>
                {
                    Result = deleted,
                    StatusCode = deleted ? 200 : 404,
                    Success = deleted,
                    Message = deleted ? "Enquiry type deleted successfully" : "Enquiry type not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting enquiry type: {ex.Message}"
                };
            }
        }
    }
}
