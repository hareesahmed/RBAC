using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.CommandHandlers
{
    public class DeleteOrganizationCommandHandler : IRequestHandler<DeleteOrganizationCommand, ResponseEntity<bool>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public DeleteOrganizationCommandHandler(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var success = await _organizationRepository.DeleteOrganizationByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    Success = success,
                    StatusCode = success ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = success ? "Organization deleted successfully." : "Organization not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error occurred while deleting organization: {ex.Message}"
                };
            }
        }
    }
}
