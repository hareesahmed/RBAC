using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Organizations.CommandHandlers
{
    public class CreateOrganizationCommandHandler : IRequestHandler<CreateOrganizationCommand, ResponseEntity<Guid>>
    {
        private readonly IOrganizationRepository _organizationRepository;

        public CreateOrganizationCommandHandler(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
        {
            var organization = new Organization
            {
                ExtId = Guid.NewGuid(),
                Name = request.Name,
                Code = request.Code,
                Domain = request.Domain,
                Status = request.Status,
                SubscriptionPlan = request.SubscriptionPlan,
                MaxUsers = request.MaxUsers,
                Settings = request.Settings,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var organizationExtId = await _organizationRepository.CreateOrganizationAsync(organization);

            return new ResponseEntity<Guid>
            {
                Result = organizationExtId,
                Success = true,
                StatusCode = StatusCodes.Status201Created,
                Message = "Organization created successfully."
            };
        }
    }
}
