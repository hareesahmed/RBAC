using Core.Application.Contact.Command;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Contact.CommandHandler
{
    public class DeleteContactCommandHandler :IRequestHandler<DeleteContactCommand, ResponseEntity<bool>>
    {
        private readonly IContactRepository _contactRepository;

        public DeleteContactCommandHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _contactRepository.DeleteContactByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "Contact deleted successfully" : "Contact not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting Contact: {ex.Message}"
                };
            }
        }
    }
}
