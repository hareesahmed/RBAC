using Core.Application.Contact.Command;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using MediatR;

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
                var result = await _repository.DeleteContactByExtIdAsync(request.ExtId);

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
