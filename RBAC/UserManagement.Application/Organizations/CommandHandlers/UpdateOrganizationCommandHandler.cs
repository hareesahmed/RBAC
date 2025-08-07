using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Organizations.CommandHandlers
{
    public class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, ResponseEntity<bool>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public UpdateOrganizationCommandHandler(IOrganizationRepository organizationRepository) => _organizationRepository = organizationRepository;

        public async Task<ResponseEntity<bool>> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var organizationEntity = new Organization
                {
                    ExtId = request.ExtId,
                    Name = request.Name,
                    Code = request.Code,
                    Domain = request.Domain,
                    Status = request.Status,
                    SubscriptionPlan = request.SubscriptionPlan,
                    MaxUsers = request.MaxUsers,
                    Settings = request.Settings,
                    CreatedAt = request.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                };

                var response = await _organizationRepository.UpdateOrganizationByExtIdAsync(organizationEntity);

                return new ResponseEntity<bool>
                {
                    Result = response,
                    Success = response,
                    StatusCode = response ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = response ? "Organization updated successfully." : "Organization not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error occurred while updating organization: {ex.Message}"
                };
            }
        }
    }
}
