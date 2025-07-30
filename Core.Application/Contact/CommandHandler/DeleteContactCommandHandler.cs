using Core.Application.BusinessTypes.Command;
using Core.Application.Contact.Command;
using Core.Domain.IRepository.BusinessTypes;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Contact.CommandHandler
{
    public class DeleteContactCommandHandler :IRequestHandler<DeleteContactCommand, ResponseEntity<bool>>
    {
        private readonly IContactRepository _repository;

        public DeleteContactCommandHandler(IContactRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Contact deleted successfully" : "Contact not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting Contact: {ex.Message}"
                };
            }
        }
    }
}
